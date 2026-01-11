namespace SonaAudio.Helpers;

public class ConvertHelper
{
    public static byte[] Convert24To16(byte[] pcm24)
    {
        int sampleCount = pcm24.Length / 3;
        byte[] pcm16 = new byte[sampleCount * 2];

        for (int i = 0; i < sampleCount; i++)
        {
            int b0 = pcm24[i * 3 + 0];
            int b1 = pcm24[i * 3 + 1];
            int b2 = pcm24[i * 3 + 2];
            
            int sample24 = (b2 << 16) | (b1 << 8) | b0;
            if ((sample24 & 0x800000) != 0) sample24 |= unchecked((int)0xFF000000);
            
            short sample16 = (short)(sample24 >> 8);

            pcm16[i * 2 + 0] = (byte)(sample16 & 0xFF);
            pcm16[i * 2 + 1] = (byte)((sample16 >> 8) & 0xFF);
        }

        return pcm16;
    }
    
    public static byte[] Convert32To16(byte[] pcm32)
    {
        int sampleCount = pcm32.Length / 4;
        byte[] pcm16 = new byte[sampleCount * 2];

        for (int i = 0; i < sampleCount; i++)
        {
            int b0 = pcm32[i * 4 + 0];
            int b1 = pcm32[i * 4 + 1];
            int b2 = pcm32[i * 4 + 2];
            int b3 = pcm32[i * 4 + 3];

            int sample32 = (b3 << 24) | (b2 << 16) | (b1 << 8) | b0;
            short sample16 = (short)(sample32 >> 16); 

            pcm16[i * 2 + 0] = (byte)(sample16 & 0xFF);
            pcm16[i * 2 + 1] = (byte)((sample16 >> 8) & 0xFF);
        }

        return pcm16;
    }

    public static short ConvertSampleToPcm16(float sample)
    {
        return (short)(Math.Clamp(sample, -1f, 1f) * 32767f);
    }
    
    public static void ConvertFloatToPcm16(float[] input, short[] output, int count)
    {
        for (int i = 0; i < count; i++)
        {
            float s = input[i];
            
            if (s > 1f) s = 1f;
            else if (s < -1f) s = -1f;
            
            output[i] = (short)(s * 32767f);
        }
    }
}