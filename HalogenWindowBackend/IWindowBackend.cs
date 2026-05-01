using HalogenTexture;

namespace HalogenWindowBackend;

public interface IWindowBackend
{
    public uint Width { get; }
    public uint Height { get; }
    public string Title { get; }
    public bool IsOpen { get; set; }

    public void Draw(ITexture texture);
}