#:property TreatWarningsAsErrors=true

// The fast verification loop. From the repo root: `dotnet run Scripts/Check.cs`.
//   (no arguments)   build, import, run only the test classes that cover the change, check for em dashes
//   --format         also run dotnet format on the changed files (about 30 s, mostly loading the project)
//   --full           the whole thing: format everything, build, import, every test, ExportRelease
//   --tests A,B      run exactly these test classes after the build
//   --slow           also print the slowest tests of the run
// Changed files come from `git status` (read only). Path prefixes map to test classes in Scripts/TestMap.txt.
// The Debug and ExportRelease builds rewrite packages.lock.json with and without the test packages, so the file is put back as it was on exit.

using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

bool full = args.Contains("--full");
bool slow = args.Contains("--slow");
string[] explicitTests = args.SkipWhile(a => a != "--tests").Skip(1).Take(1).SelectMany(a => a.Split(',', StringSplitOptions.RemoveEmptyEntries)).ToArray();

Stopwatch total = Stopwatch.StartNew();
string lockBefore = File.ReadAllText("packages.lock.json");
AppDomain.CurrentDomain.ProcessExit += (_, _) =>
{
    if (File.ReadAllText("packages.lock.json") != lockBefore)
    {
        File.WriteAllText("packages.lock.json", lockBefore);
    }
};

List<string> changed = Changed();
List<string> changedCode = changed.Where(f => f.EndsWith(".cs", StringComparison.Ordinal) && File.Exists(f)).ToList();
Console.WriteLine($"{changed.Count} changed files ({changedCode.Count} C#)");

if (full)
{
    Step("format", "dotnet", "format ZombieSurvival.csproj", allowFail: true);
}
else if (args.Contains("--format") && changedCode.Count > 0)
{
    Step("format changed", "dotnet", $"format ZombieSurvival.csproj --include {string.Join(' ', changedCode)}", allowFail: true);
}

Step("build", "dotnet", "build ZombieSurvival.csproj --nologo -v q -clp:ErrorsOnly");
Step("import", "godot", "--headless --audio-driver Dummy --path . --import");

string[] tests = explicitTests.Length > 0 ? explicitTests : full ? [] : Affected(changed);
if (full || tests.Length > 0)
{
    string selector = full ? "--run-tests" : $"--run-tests={string.Join(',', tests)}";
    Console.WriteLine(full ? "tests: all" : $"tests: {string.Join(", ", tests)}");
    (int code, string output) = Run("godot", $"--headless --audio-driver Dummy --path . {selector} --quit-on-finish", timed: true);
    List<string> lines = output.Split('\n').ToList();
    foreach (string line in lines.Where(l => l.Contains("Test failed") || l.Contains("Error occurred") || l.Contains("Test results") || l.Contains("does not match")))
    {
        Console.WriteLine(line.Trim());
    }

    bool failed = code != 0 || lines.Any(l => (l.Contains("Failed: ") && !l.Contains("Failed: 0")) || l.Contains("does not match") || (l.Contains("Test results") && l.Contains("Passed: 0")));

    if (slow || full)
    {
        PrintSlow(lines.ToArray());
    }

    if (failed)
    {
        Console.WriteLine("TESTS FAILED (or a class ran zero tests)");
        return 1;
    }
}
else
{
    Console.WriteLine("no test class covers this change (see Scripts/TestMap.txt)");
}

if (full)
{
    Step("export build", "dotnet", "build -c ExportRelease --nologo -v q -clp:ErrorsOnly");
}

string[] dashes = changed.Where(f => File.Exists(f) && (f.EndsWith(".cs") || f.EndsWith(".md"))).Where(f => File.ReadAllText(f).Contains((char)0x2014)).ToArray();
if (dashes.Length > 0)
{
    Console.WriteLine($"EM DASH in: {string.Join(", ", dashes)}");
    return 1;
}

Console.WriteLine($"done in {total.Elapsed.TotalSeconds:0} s");
return 0;

void Step(string name, string file, string arguments, bool allowFail = false)
{
    Stopwatch watch = Stopwatch.StartNew();
    (int code, string output) = Run(file, arguments);
    Console.WriteLine($"{name}: {(code == 0 ? "ok" : "FAILED")} ({watch.Elapsed.TotalSeconds:0.0} s)");
    if (code != 0 && !allowFail)
    {
        Console.WriteLine(output);
        Environment.Exit(1);
    }
}

(int Code, string Output) Run(string file, string arguments, bool timed = false)
{
    ProcessStartInfo info = new(file, arguments) { RedirectStandardOutput = true, RedirectStandardError = true };
    using Process process = Process.Start(info)!;
    StringBuilder builder = new();
    Stopwatch watch = Stopwatch.StartNew();
    void Add(string? line)
    {
        if (line != null)
        {
            lock (builder)
            {
                builder.AppendLine(timed ? $"{watch.Elapsed.TotalSeconds:0.00}\t{line}" : line);
            }
        }
    }

    process.OutputDataReceived += (_, e) => Add(e.Data);
    process.ErrorDataReceived += (_, e) => Add(e.Data);
    process.BeginOutputReadLine();
    process.BeginErrorReadLine();
    process.WaitForExit();
    return (process.ExitCode, builder.ToString());
}

void PrintSlow(string[] lines)
{
    List<(double Time, string Name)> starts = [];
    foreach (string line in lines)
    {
        Match match = Regex.Match(line, @"^([\d.]+)\t.*>> (\S+::\S+) \[Test\] > Test started");
        if (match.Success)
        {
            starts.Add((double.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), match.Groups[2].Value));
        }
    }

    double end = lines.Select(l => Regex.Match(l, @"^([\d.]+)\t")).Where(m => m.Success).Select(m => double.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture)).DefaultIfEmpty(0).Max();
    List<(double Seconds, string Name)> durations = starts.Select((s, i) => ((i + 1 < starts.Count ? starts[i + 1].Time : end) - s.Time, s.Name)).OrderByDescending(d => d.Item1).Take(8).ToList();
    Console.WriteLine("slowest tests:");
    foreach ((double seconds, string name) in durations)
    {
        Console.WriteLine($"  {seconds,5:0.0} s  {name}");
    }
}

List<string> Changed()
{
    (int _, string status) = Run("git", "status --porcelain -uall");
    return status.Split('\n', StringSplitOptions.RemoveEmptyEntries)
        .Select(l => l[3..].Trim().Split(" -> ").Last().Trim('"'))
        .ToList();
}

string[] Affected(List<string> files)
{
    HashSet<string> classes = [];
    string[] map = File.ReadAllLines("Scripts/TestMap.txt").Where(l => l.Contains('=') && !l.StartsWith('#')).ToArray();
    HashSet<string> existing = Directory.GetFiles("Tests/Unit", "*.cs").Where(f => File.ReadAllText(f).Contains("[Test]")).Select(f => Path.GetFileNameWithoutExtension(f)).ToHashSet();
    foreach (string file in files.Where(f => f.EndsWith(".cs", StringComparison.Ordinal)))
    {
        string name = Path.GetFileNameWithoutExtension(file);
        if (file.StartsWith("Tests/Unit/", StringComparison.Ordinal) && existing.Contains(name))
        {
            classes.Add(name);
            continue;
        }

        string stem = name.Split('.')[0];
        if (existing.Contains(stem + "Tests"))
        {
            classes.Add(stem + "Tests");
        }

        string? best = map.Where(l => file.StartsWith(l.Split('=')[0], StringComparison.Ordinal)).OrderByDescending(l => l.Split('=')[0].Length).FirstOrDefault();
        if (best != null)
        {
            foreach (string cls in best.Split('=')[1].Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                classes.Add(cls);
            }
        }
    }

    classes.RemoveWhere(c => !existing.Contains(c));
    return classes.Order().ToArray();
}
