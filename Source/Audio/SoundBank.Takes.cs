namespace Markwardt.ZombieSurvival;

public static partial class SoundBank
{
    private static readonly string[] deathNames = ["die_deep", "die_high", "die_wet"];

    // A later take is the first one performed another way, so it is still the same thing heard but not the same recording.
    private static float[] BuildTake(string sound, int take, SeededRandom random)
    {
        float[] first = Build(sound);
        float[] made = sound.StartsWith("step_", StringComparison.Ordinal) ? StepTake(first, take, random)
            : sound.StartsWith("groan", StringComparison.Ordinal) || sound == "hurt" || sound.StartsWith("die", StringComparison.Ordinal) ? VoiceTake(first, take, random)
            : sound.StartsWith("shot_", StringComparison.Ordinal) ? ShotTake(sound, first, take, random)
            : sound.StartsWith("pickup", StringComparison.Ordinal) || sound.StartsWith("reload", StringComparison.Ordinal) || sound is "click" or "dryfire" or "hencluck" ? HandlingTake(first, take, random)
            : StrikeTake(first, take, random);

        // A take is never louder than the sound it came from, so the loudness the game asks for holds.
        return Finish(Peak(first), made);
    }

    // The other foot, heel then toe, and a sole that drags before it lands.
    private static float[] StepTake(float[] step, int take, SeededRandom random)
        => take switch
        {
            1 => Scale(Resample(step, 0.86f), 0.85f),
            2 => Sum(Scale(step, 0.75f), Place(Scale(Resample(step, 1.22f), 0.65f), 0.034f)),
            _ => Sum(HighPass(Noise(random, 0.06f, 0.16f, 0.025f, 0.034f, 2600f, 900f), 0.08f), Place(Resample(step, 1.07f), 0.026f)),
        };

    // Lower and drawn out, caught half way in the throat, and broken into two cries.
    private static float[] VoiceTake(float[] voice, int take, SeededRandom random)
    {
        switch (take)
        {
            case 1:
                return Tremble(Resample(voice, 0.83f), 6f + (random.Float() * 2f), 0.4f);
            case 2:
                float[] caught = Resample(voice, 1.09f);
                for (int i = 0; i < caught.Length; i++)
                {
                    float away = Math.Abs((i / (float)caught.Length) - 0.42f) / 0.1f;
                    caught[i] *= Math.Clamp(away, 0.08f, 1f);
                }

                return caught;
            default:
                int cut = (int)(voice.Length * 0.4f);
                float[] head = Resample(voice[..cut], 1.2f);
                float[] tail = Resample(voice[(cut / 2)..], 0.93f);
                Fade(head);
                return Sum(head, Place(tail, (head.Length / (float)rate) + 0.03f));
        }
    }

    // A duller, heavier strike, and a sharper one with the knock of something loose after it.
    private static float[] StrikeTake(float[] strike, int take, SeededRandom random)
        => take == 1
            ? Smooth(Resample(strike, 0.87f), 0.55f)
            : Sum(Resample(strike, 1.15f), Place(Noise(random, 0.03f, 0.22f * Peak(strike), 0.001f, 0.026f, 3800f, 1200f), 0.045f));

    // The same gun heard again: only a hair lower with a longer slap of its report, or a hair higher with its brass or action after it. Any further and it would sound like another gun.
    private static float[] ShotTake(string sound, float[] shot, int take, SeededRandom random)
    {
        float peak = Peak(shot);
        if (take == 1)
        {
            float[] low = Resample(shot, 0.95f);
            return Sum(low, Place(Smooth(Scale(low, 0.22f), 0.25f), 0.11f));
        }

        float[] high = Resample(shot, 1.04f);
        return sound switch
        {
            "shot_bow" or "shot_sling" or "shot_crossbow" => Sum(high, Place(Noise(random, 0.05f, 0.18f * peak, 0.002f, 0.04f, 2600f, 900f), 0.06f)),
            "shot_shotgun" or "shot_sawedoff" => Sum(high, Place(Noise(random, 0.05f, 0.35f * peak, 0.001f, 0.04f, 3000f, 1200f), 0.34f), Place(Noise(random, 0.05f, 0.4f * peak, 0.001f, 0.045f, 2200f, 800f), 0.44f)),
            _ => Sum(high, Place(Tone(0.04f, 3900f, 3500f, 0, 0.1f * peak, 0.001f, 0.035f), 0.24f), Place(Tone(0.03f, 3300f, 3100f, 0, 0.06f * peak, 0.001f, 0.025f), 0.31f)),
        };
    }

    // A thing handled again: held a little lower, or quicker in the hand with a small brush before it lands.
    private static float[] HandlingTake(float[] sound, int take, SeededRandom random)
        => take == 1
            ? Resample(sound, 0.92f)
            : Sum(Noise(random, 0.02f, 0.2f * Peak(sound), 0.001f, 0.016f, 3000f, 1400f), Place(Resample(sound, 1.08f), 0.014f));

    private static float[] Resample(float[] data, float ratio)
    {
        float[] made = new float[Math.Max(1, (int)(data.Length / ratio))];
        for (int i = 0; i < made.Length; i++)
        {
            float at = i * ratio;
            int index = Math.Min((int)at, data.Length - 1);
            float next = data[Math.Min(index + 1, data.Length - 1)];
            made[i] = Mathf.Lerp(data[index], next, at - (int)at);
        }

        return made;
    }

    private static float[] Tremble(float[] data, float hertz, float depth)
    {
        for (int i = 0; i < data.Length; i++)
        {
            data[i] *= 1f - (depth * (0.5f + (0.5f * MathF.Sin(i / (float)rate * Mathf.Tau * hertz))));
        }

        return data;
    }

    private static void Fade(float[] data)
    {
        int length = Math.Min(data.Length, rate / 50);
        for (int i = 0; i < length; i++)
        {
            data[data.Length - 1 - i] *= i / (float)length;
        }
    }

    private static float Peak(float[] data)
        => data.Length == 0 ? 0f : data.Max(Math.Abs);

    // The deaths of the heavy, the quick and the waterlogged dead: the common death cry in their own register.
    private static float[]? BuildDeath(string name, SeededRandom random)
        => name switch
        {
            "die_deep" => Finish(0.75f, Resample(Build("die"), 0.68f), Place(Tone(0.18f, 75f, 32f, 0, 0.7f, 0.002f, 0.16f), 0.34f)),
            "die_high" => Finish(0.6f, Resample(Build("die"), 1.42f), Tone(0.3f, 620f, 240f, 1, 0.18f, 0.005f, 0.27f, 13f)),
            "die_wet" => Finish(0.7f, Smooth(Resample(Build("die"), 0.9f), 0.45f), Place(Noise(random, 0.3f, 0.6f, 0.02f, 0.26f, 900f, 250f), 0.12f), Place(Tone(0.09f, 240f, 90f, 0, 0.5f, 0.004f, 0.08f), 0.3f)),
            _ => null,
        };
}
