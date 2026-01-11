using OpenTK.Audio.OpenAL;
using SonaAudio.Codecs;

namespace SonaAudio.Components;

public class AudioSample
{
    internal float[] Samples { get; init; }
    internal int Channels { get; init; }
    internal int BitsPerSample { get; init; }
    internal int SampleRate { get; init; }
    internal ALFormat Format { get; init; }
    
    public string Path { get; init; }
    public TimeSpan Duration { get; init; }
    public string Author { get; init; }
    public string Title { get; init; }

    public AudioSample(string filePath, AudioFileType type, string author  = "", string title = "")
    {
        var reader = new AudioFileReader(type);
        
        reader.Read(filePath, out var samples, out var channels, out var bitsPerSample, out var sampleRate);
        
        Path = filePath;
        Author = author;
        Title = title;
        
        Samples = samples;
        Channels = channels;
        BitsPerSample = bitsPerSample;
        SampleRate = sampleRate;
        Format = channels == 1 
            ? (bitsPerSample == 8 ? ALFormat.Mono8 : ALFormat.Mono16)
            : (bitsPerSample == 8 ? ALFormat.Stereo8 : ALFormat.Stereo16);
        
        Duration = TimeSpan.FromSeconds((double)samples.Length / (sampleRate * channels));
    }
}