using OpenTK.Audio.OpenAL;
using SonaAudio.Components;

namespace SonaAudio.Core;

public static class AudioManager
{
    private static readonly List<AudioSource> AudioSources = new();

    public static void Update()
    {
        foreach (var source in AudioSources)
            source.UpdateStream();
    }

    public static void RegisterSource(AudioSource source)
    {
        AudioSources.Add(source);
    }
    
    public static string GetError()
    {
        return AL.GetError().ToString();
    }
}