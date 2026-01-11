using SonaAudio.Components.Time;
using SonaAudio.Effects;

namespace SonaAudio.Components.Source;

public class AudioEffectManager
{
    private readonly List<AudioEffect> _effects = new();
    
    public void Add(AudioEffect effect)
    {
        _effects.Add(effect);
    }

    public void Remove(AudioEffect effect)
    {
        _effects.Remove(effect);
    }

    public T? Get<T>() where T : AudioEffect
    {
        return _effects.OfType<T>().FirstOrDefault();
    }

    public void Process(float[] output, int count, int channels, int sampleRate)
    {
        foreach (var effect in _effects)
            effect.Process(output, count, channels, sampleRate);
    }
}