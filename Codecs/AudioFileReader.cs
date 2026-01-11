using SonaAudio.Helpers;

namespace SonaAudio.Codecs;

public class AudioFileReader
{
    private readonly AudioFileType _audioFileType;

    public AudioFileReader(AudioFileType audioFileType)
    {
        _audioFileType = audioFileType;
    }
    
    public void Read(string path, out float[] samples, out int channels, out int bits, out int sampleRate)
    {
        using var reader = new BinaryReader(File.OpenRead(path));

        switch (_audioFileType)
        {
            case AudioFileType.WAV:
                ReadWav(reader, out samples, out channels, out bits, out sampleRate);
                break;
            case AudioFileType.MP3:
                ReadWav(reader, out samples, out channels, out bits, out sampleRate);
                break;
            case AudioFileType.OGG:
                ReadWav(reader, out samples, out channels, out bits, out sampleRate);
                break;
            default:
                ReadWav(reader, out samples, out channels, out bits, out sampleRate);
                break;
        }
    }

    private void ReadWav(BinaryReader reader, out float[] samples, out int channels, out int bits, out int sampleRate)
    {
        if (new string(reader.ReadChars(4)) != "RIFF") throw new Exception("Not a WAV file");
        reader.ReadInt32();
        if (new string(reader.ReadChars(4)) != "WAVE") throw new Exception("Not a WAV file");

        channels = 0;
        bits = 0;
        sampleRate = 0;
        samples = null;
        byte[] pcm16 = null;
        
        while (reader.BaseStream.Position < reader.BaseStream.Length)
        {
            string chunkId = new string(reader.ReadChars(4));
            int chunkSize = reader.ReadInt32();

            switch (chunkId)
            {
                case "fmt ":
                    reader.ReadInt16();
                    channels = reader.ReadInt16();
                    sampleRate = reader.ReadInt32();
                    reader.ReadInt32();
                    reader.ReadInt16();
                    bits = reader.ReadInt16();
                    if (chunkSize > 16)
                        reader.ReadBytes(chunkSize - 16);
                    break;

                case "data":
                    pcm16 = reader.ReadBytes(chunkSize);
                    break;
                default:
                    reader.ReadBytes(chunkSize);
                    break;
            }
        }

        if (pcm16 == null) throw new Exception("No data chunk found in WAV");

        if (bits == 24)
        {
            pcm16 = ConvertHelper.Convert24To16(pcm16);
            bits = 16;
        }
        else if (bits == 32)
        {
            pcm16 = ConvertHelper.Convert32To16(pcm16);
            bits = 16;
        }
        
        int sampleCount = pcm16.Length / 2;
        samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            short pcm = BitConverter.ToInt16(pcm16, i * 2);
            samples[i] = pcm / 32768f;
        }
    }
}