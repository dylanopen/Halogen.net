using HalogenColour;
using HalogenTexture;
using HalogenWindow;
using HalogenWindowMinifb;

namespace BasicExample;

class Program
{
    static void Main(string[] args)
    {
        Window window = new Window(new MinifbWindow(1600, 900, "Basic Halogen Example"));

        PixelTexture texture = new PixelTexture(1600, 900, new Colour(95, 31, 255));
        
        while (window.IsRunning)
        {
            window.DisplayTexture(texture);
        }
    }
}