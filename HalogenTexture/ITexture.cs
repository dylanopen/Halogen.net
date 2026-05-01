using HalogenColour;

namespace HalogenTexture;

public interface ITexture
{
    public uint Width { get; }
    public uint Height { get; }

    public IRgbaColour GetPixel(uint x, uint y)
    {
        return GetPixel(y * Width + x);
    }
    public IRgbaColour GetPixel(uint pos);
    public IRgbaColour[] GetPixels();

    public void SetPixel(uint x, uint y, IRgbaColour colour);
}