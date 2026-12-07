#:property TreatWarningsAsErrors=true

// Runs one AutoPilot scenario on a virtual display with no real audio and prints where the screenshots went.
// From the repo root: `dotnet run --file Scripts/Shoot.cs -- <scenario> [outDir]` (default outDir /tmp/shoot_<scenario>).
// Build first (`dotnet build ZombieSurvival.csproj`); a scenario takes 10 to 60 s, so run only the one for the area you changed.

using System.Diagnostics;

if (args.Length == 0)
{
    Console.WriteLine("usage: Shoot.cs <scenario> [outDir]");
    return 2;
}

string scenario = args[0];
string output = args.Length > 1 ? args[1] : $"/tmp/shoot_{scenario}";
Directory.CreateDirectory(output);
ProcessStartInfo info = new("xvfb-run", $"-a -s \"-screen 0 1280x720x24\" godot --path . --audio-driver Dummy --rendering-driver opengl3 -- --auto={scenario} --out={output}")
{
    RedirectStandardOutput = true,
    RedirectStandardError = true,
};
Stopwatch watch = Stopwatch.StartNew();
using Process process = Process.Start(info)!;
string text = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
process.WaitForExit();
foreach (string line in text.Split('\n').Where(l => l.Contains("ERROR") || l.Contains("SCRIPT") || l.Contains("xception") || l.Contains("autopilot", StringComparison.OrdinalIgnoreCase)))
{
    Console.WriteLine(line.Trim());
}

Console.WriteLine($"{scenario}: exit {process.ExitCode}, {watch.Elapsed.TotalSeconds:0} s, {Directory.GetFiles(output, "*.png").Length} screenshots in {output}");
return process.ExitCode;
