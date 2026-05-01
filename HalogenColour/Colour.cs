namespace HalogenColour;

public class Colour : IRgbaColour {
    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }
    public byte A { get; set; }

    public Colour(byte r, byte g, byte b, byte a)
    {
        R = r;
        G = g;
        B = b;
        A = a;
    }

    public Colour(int r, int g, int b, int a)
    {
        R = (byte)r;
        G = (byte)g;
        B = (byte)b;
        A = (byte)a;
    }

    public Colour(byte r, byte g, byte b)
        : this(r, g, b, (byte)255)
    { }
    
    public Colour(int r, int g, int b)
        : this(r, g, b, 255)
    { }
}