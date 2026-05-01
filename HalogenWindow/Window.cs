using HalogenTexture;
using HalogenWindowBackend;

namespace HalogenWindow;

public class Window
{
    public IWindowBackend Backend { get; set; }

    public bool IsRunning
    {
        get => field && Backend.IsOpen;
        set;
    } = true;
    
    public Window(IWindowBackend backend)
    {
        Backend = backend;
    }

    public void DisplayTexture(ITexture texture)
    {
        Backend.Draw(texture);
    }
}