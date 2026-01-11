namespace SonaAudio.Components.Time;

public class AudioTime
{
    public double Cursor { get; internal set; }

    public float Speed
    {
        get => _speed;
        set
        {
            value = Math.Clamp(value, 0.1f, 20f);
            _speed = value;
        }
    }

    private float _speed = 1f;
}