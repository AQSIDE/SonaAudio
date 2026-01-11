using SonaAudio.Components.Time;

namespace SonaAudio.Effects;

public class GainEffect :  AudioEffect
{
    private float _gain = 0.5f;

    public float Gain
    {
        get => _gain;
        set
        {
            value = Math.Clamp(value, 0f, 10f);
            _gain = value;
        }
    }
    
    public override void Process(float[] samples, int count, int channels, int sampleRate)
    {
        for (int i = 0; i < count; i++)
        {
            samples[i] *= Gain;
        }
    }
}