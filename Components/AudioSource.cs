using OpenTK.Audio.OpenAL;
using SonaAudio.Components.Source;
using SonaAudio.Components.Time;
using SonaAudio.Core;
using SonaAudio.Effects;

namespace SonaAudio.Components;

public class AudioSource
{
    public AudioSample? AudioSample
    {
        get => _audioSample;
        set
        {
            if (_audioSample == value) return;

            _audioSample = value;
        }
    }

    public readonly AudioTime Time = new();
    public readonly AudioEffectManager Effects = new();
    private readonly AudioBufferManager _buffer;

    public bool IsPlaying { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsStopped => !IsPlaying && !IsPaused;
    public bool IsLooping { get; set; }

    private AudioSample? _audioSample;
    private AudioListener _listener;

    private readonly int _source;

    public AudioSource(AudioListener listener, AudioSample? audioSample = null)
    {
        _listener = listener;
        _audioSample = audioSample;

        _source = AL.GenSource();

        _buffer = new AudioBufferManager(Effects, Time);

        IsPlaying = false;
        IsPaused = false;

        Effects.Add(new GainEffect());

        AudioManager.RegisterSource(this);
    }

    internal void UpdateStream()
    {
        if (!IsPlaying || AudioSample == null) return;

        AL.GetSource(_source, ALGetSourcei.BuffersProcessed, out int processed);

        for (int i = 0; i < processed; i++)
        {
            if (!_buffer.FillStream(_source, AudioSample))
            {
                if (!IsLooping)
                    Stop();
                else
                    Restart();
                
                return;
            }
        }
    }

    public void Play()
    {
        if (AudioSample == null || IsPlaying) return;

        if (IsPaused)
        {
            AL.SourcePlay(_source);
            IsPaused = false;
            IsPlaying = true;
            return;
        }

        Restart();
    }

    public void Pause()
    {
        if (!IsPlaying) return;

        AL.SourcePause(_source);

        IsPaused = true;
        IsPlaying = false;
    }
    
    public void Restart()
    {
        if (AudioSample == null) return;
        
        Time.Cursor = 0f;
        AL.SourceStop(_source);
        AL.Source(_source, ALSourcei.Buffer, 0);

        _buffer.FillStart(_source, AudioSample);
        AL.SourcePlay(_source);

        IsPaused = false;
        IsPlaying = true;
    }

    public void Stop()
    {
        AL.SourceStop(_source);
        AL.Source(_source, ALSourcei.Buffer, 0);

        Time.Cursor = 0f;

        IsPaused = false;
        IsPlaying = false;
    }
}