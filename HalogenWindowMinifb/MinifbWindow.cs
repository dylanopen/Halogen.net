using HalogenColour;
using HalogenTexture;
using HalogenWindowBackend;

namespace HalogenWindowMinifb;

public class MinifbWindow : IWindowBackend
{
    public uint Width { get; }
    public uint Height { get; }
    public string Title { get; }

    public bool IsOpen
    {
        get => field && miniWindow.WaitForSync();
        set;
    }

    private MiniFB.Window miniWindow;
    
    public void Draw(ITexture texture)
    {
        MiniFB.UpdateState updateState = miniWindow.Update(textureToMiniBuffer(texture));
        if (updateState != MiniFB.UpdateState.Ok)
        {
            IsOpen = false;
        }
    }

    public MinifbWindow(uint width, uint height, string title)
    {
        Width = width;
        Height = height;
        Title = title;
        IsOpen = true;

        miniWindow = new MiniFB.Window(Title, Width, Height);
    }

    private static MiniFB.Argb[] textureToMiniBuffer(ITexture texture)
    {
        IRgbaColour[] pixels = texture.GetPixels();
        MiniFB.Argb[] miniBuffer = new MiniFB.Argb[texture.Width*texture.Height];
        for (int i = 0; i < texture.Width * texture.Height; i++)
        {
            IRgbaColour colour = pixels[i];
            miniBuffer[i] = new MiniFB.Argb(colour.A, colour.R, colour.G, colour.B);
        }
        return miniBuffer;
    }
}