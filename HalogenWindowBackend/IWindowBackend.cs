namespace HalogenWindowBackend;

public interface IWindowBackend
{
    public int Width { get; }
    public int Height { get; }
    public string Title { get; }
    public bool IsOpen { get; }
}