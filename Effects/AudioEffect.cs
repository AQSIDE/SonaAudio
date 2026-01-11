using SonaAudio.Components.Time;

namespace SonaAudio.Effects;

public abstract class AudioEffect
{
    public abstract void Process(float[] samples, int count, int channels, int sampleRate);
}