using System.Numerics;
using OpenTK.Audio.OpenAL;

namespace SonaAudio.Components;

public class AudioListener : IDisposable
{
    internal ALDevice Device { get; }
    internal ALContext Context { get; }

    public AudioListener()
    {
        Device = ALC.OpenDevice(null);
        Context = ALC.CreateContext(Device, (int[])null);
        ALC.MakeContextCurrent(Context);
    }
    
    public void Dispose()
    {
        ALC.DestroyContext(Context);
        ALC.CloseDevice(Device);
    }
}