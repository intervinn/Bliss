using SDL;

namespace Bliss.Graphics;

/// <summary>
/// Handles textures
/// </summary>
public sealed class SDLTexturePool : IDisposable
{
    public Dictionary<string, IntPtr> Surfaces { get; private set; } = new();
    public Dictionary<string, IntPtr> Textures { get; private set; } = new();
    
    private unsafe SDL_Surface* LoadSurface(string filePath)
    {
        var exists = Surfaces.TryGetValue(filePath, out var surfacePtr);
        if (exists)
        {
            return (SDL_Surface*)surfacePtr;
        }
        
        SDL_Surface* surface = SDL3.SDL_LoadPNG(filePath);
        if (surface == null)
        {
            throw new Exception("Could not load surface " + filePath);
        }

        Surfaces.Add(filePath, (IntPtr)surface);
        return surface;
    }

    public unsafe void ClearSurfaces()
    {
        foreach (var surface in Surfaces.Values)
        {
            var surfacePtr = (SDL_Surface*)surface;
            SDL3.SDL_DestroySurface(surfacePtr);
        }
        Surfaces.Clear();
    }

    public unsafe void ClearTextures()
    {
        foreach (var texture in Textures.Values)
        {
            var texturePtr = (SDL_Texture*)texture;
            SDL3.SDL_DestroyTexture(texturePtr);
        }
        Textures.Clear();
    }

    public unsafe IntPtr LoadTexture(SDL_Renderer* renderer, string filePath)
    {
        var exists = Textures.TryGetValue(filePath, out var texturePtr);
        if (exists)
        {
            return texturePtr;
        }
        
        var surface = LoadSurface(filePath);
        var texture = SDL3.SDL_CreateTextureFromSurface(renderer, surface);
        if (texture == null)
        {
            throw new Exception("Could not load texture " + filePath);
        }
        
        Textures.Add(filePath, (IntPtr)texture);
        return (IntPtr)texture;
    }

    public void Dispose()
    {
        ClearSurfaces();
        ClearTextures();
    }
}