using HalogenColour;

namespace HalogenTexture;

public class PixelTexture : ITexture
{
    public uint Width { get; }
    public uint Height { get; }

    private IRgbaColour[] pixels;

    public PixelTexture(uint width, uint height, IRgbaColour colour)
    {
        Width = width;
        Height = height;
        pixels = new IRgbaColour[Width * Height];
        for (int i = 0; i < Width * Height; i++)
        {
            pixels[i] = colour;
        }
    }
    
    public IRgbaColour GetPixel(uint pos)
    {
        return pixels[pos];
    }

    public IRgbaColour[] GetPixels()
    {
        return pixels;
    }

    public void SetPixel(uint x, uint y, IRgbaColour colour)
    {
        pixels[y * Width + x] = colour;
    }
}