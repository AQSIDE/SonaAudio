using System.Runtime.InteropServices;
using OpenTK.Audio.OpenAL;
using SonaAudio.Components.Time;
using SonaAudio.Helpers;

namespace SonaAudio.Components.Source;

internal class AudioBufferManager : IDisposable
{
    private readonly int[] _buffers;
    private readonly short[] _pcmBuffer;
    private readonly float[] _mixBuffer;
    
    private GCHandle _gcHandle;
    
    private readonly AudioEffectManager _effectManager;
    private readonly AudioTime _audioTime;
    
    private const int BufferCount = 5;
    private const int BufferSize = 1024;
    
    public AudioBufferManager(AudioEffectManager effectManager, AudioTime audioTime)
    {
        _buffers = AL.GenBuffers(BufferCount);
        _pcmBuffer = new short[BufferSize];
        _mixBuffer = new float[BufferSize];
        
        _effectManager = effectManager;
        _audioTime = audioTime;
    }
    
    public void FillStart(int sourceId, AudioSample sample)
    {
        for (int i = 0; i < BufferCount; i++)
        {
            if (!FillAndQueueBuffer(sourceId, _buffers[i], sample))
                break;
        }
    }

    public bool FillStream(int sourceId, AudioSample sample)
    {
        int buffer = AL.SourceUnqueueBuffer(sourceId);
        return FillAndQueueBuffer(sourceId, buffer, sample);
    }
    
    private bool FillAndQueueBuffer(int sourceId, int buffer, AudioSample sample)
    {
        int written = FillMixBuffer(_mixBuffer, BufferSize, sample);
        if (written == 0) return false;
        
        ConvertHelper.ConvertFloatToPcm16(_mixBuffer, _pcmBuffer, written);
        
        WriteToOpenALBuffer(buffer, _pcmBuffer, written, sample);
        
        AL.SourceQueueBuffer(sourceId, buffer);
        return true;
    }
    
    private int FillMixBuffer(float[] output, int count, AudioSample audioSample)
    {
        var data = audioSample.Samples;
        int channels = audioSample.Channels;
        int written = 0;
    
        double cursor = _audioTime.Cursor; 
        float speed = _audioTime.Speed;
        
        int samplesToFill = count / channels; 

        for (int i = 0; i < samplesToFill; i++)
        {
            int i0 = (int)cursor;
            int i1 = i0 + 1;
            
            if (i1 * channels >= data.Length)
                break;

            float frac = (float)(cursor - i0);

            if (channels == 1)
            {
                float s0 = data[i0];
                float s1 = data[i1];
                output[written++] = s0 + (s1 - s0) * frac;
            }
            else if (channels == 2)
            {
                int left0 = i0 * 2;
                int right0 = left0 + 1;
                int left1 = i1 * 2;
                int right1 = left1 + 1;
                
                float sL0 = data[left0];
                float sL1 = data[left1];
                output[written++] = sL0 + (sL1 - sL0) * frac;
                
                float sR0 = data[right0];
                float sR1 = data[right1];
                output[written++] = sR0 + (sR1 - sR0) * frac;
            }

            cursor += speed;
        }
    
        _audioTime.Cursor = (float)cursor;

        if (written > 0)
        {
            if (written < count)
                Array.Clear(output, written, count - written);

            _effectManager.Process(output, written, channels, audioSample.SampleRate);
        }

        return written;
    }
    
    private void WriteToOpenALBuffer(int buffer, short[] data, int count, AudioSample sample)
    {
        _gcHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
        try
        {
            AL.BufferData(
                buffer,
                sample.Format,
                _gcHandle.AddrOfPinnedObject(),
                count * sizeof(short),
                sample.SampleRate
            );
        }
        finally
        {
            _gcHandle.Free();
        }
    }
    
    public void Dispose()
    {
        AL.DeleteBuffers(_buffers);
    }
}