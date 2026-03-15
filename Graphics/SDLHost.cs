namespace Bliss.Graphics;

public sealed class SDLHost : IDisposable
{
    public int WindowWidth { get; private set; }
    public int WindowHeight { get; private set; }
    public SDLRenderer Renderer { get; private set; }
    public SDLTexturePool TexturePool { get; private set; }
    
    public SDLHost(int windowWidth, int windowHeight)
    {
        WindowWidth = windowWidth;
        WindowHeight = windowHeight;
        Renderer = new SDLRenderer(WindowWidth, WindowHeight);
        TexturePool = new SDLTexturePool();
    }

    public unsafe IntPtr LoadTexture(string filePath)
    {
        return TexturePool.LoadTexture(Renderer.Renderer, filePath);
    }

    public void Dispose()
    {
        Renderer.Dispose();
        TexturePool.Dispose();
    }
}