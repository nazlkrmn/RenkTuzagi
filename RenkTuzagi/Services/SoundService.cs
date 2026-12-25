using System.Media;

namespace RenkTuzagi.Services;

/// <summary>
/// Kısa bip seslerini bellekte WAV olarak üretir; ayrı ses dosyası gerekmez.
/// </summary>
internal static class SoundService
{
    private static readonly SoundPlayer CorrectSound = Create(880, 90);
    private static readonly SoundPlayer WrongSound = Create(200, 180);
    private static readonly SoundPlayer TickSound = Create(520, 80);

    public static bool Enabled { get; set; } = true;

    public static void Correct() => Play(CorrectSound);
    public static void Wrong() => Play(WrongSound);
    public static void Tick() => Play(TickSound);

    private static void Play(SoundPlayer player)
    {
        if (!Enabled)
            return;

        try
        {
            player.Stream!.Position = 0;
            player.Play();
        }
        catch (Exception)
        {
            // Ses aygıtı yoksa oyun sessiz devam eder.
        }
    }

    private static SoundPlayer Create(int frequency, int milliseconds)
    {
        const int sampleRate = 22050;
        int samples = sampleRate * milliseconds / 1000;
        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);

        writer.Write("RIFF"u8);
        writer.Write(36 + samples * 2);
        writer.Write("WAVE"u8);
        writer.Write("fmt "u8);
        writer.Write(16);
        writer.Write((short)1);      // PCM
        writer.Write((short)1);      // tek kanal
        writer.Write(sampleRate);
        writer.Write(sampleRate * 2);
        writer.Write((short)2);
        writer.Write((short)16);
        writer.Write("data"u8);
        writer.Write(samples * 2);

        for (int i = 0; i < samples; i++)
        {
            double fade = 1.0 - (double)i / samples;
            double value = Math.Sin(2 * Math.PI * frequency * i / sampleRate);
            writer.Write((short)(value * fade * 9000));
        }

        writer.Flush();
        stream.Position = 0;
        return new SoundPlayer(stream);
    }
}
