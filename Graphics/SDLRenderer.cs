using System.Runtime.CompilerServices;
using SDL;

namespace Bliss.Graphics;

/// <summary>
/// Handles window management and rendering
/// </summary>
public sealed unsafe class SDLRenderer : IDisposable
{
    private SDL_Window* _window = null;
    private SDL_Renderer* _renderer = null;
    
    public SDL_Renderer* Renderer => _renderer;

    private int _windowHeight;
    private int _windowWidth;

    public double FrameTime => SDL3.SDL_GetTicks() / 1000.0;

    public SDLRenderer(int width, int height)
    {
        _windowWidth = width;
        _windowHeight = height;
    }
    
    public void Dispose()
    {
        SDL3.SDL_DestroyWindow(_window);
        SDL3.SDL_DestroyRenderer(_renderer);
        SDL3.SDL_Quit();
    }

    public void Init()
    {
        SDL3.SDL_SetAppMetadata("Bliss", "1.0", "bliss.cs");
        if (!SDL3.SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO))
        {
            throw new Exception("SDL init failed");
        }
        
        fixed (SDL_Window** winPtr = &_window)
        fixed (SDL_Renderer** rendererPtr = &_renderer)
        {
            if (!SDL3.SDL_CreateWindowAndRenderer("bliss", _windowWidth, _windowHeight, SDL_WindowFlags.SDL_WINDOW_RESIZABLE, winPtr, rendererPtr))
            {
                throw new Exception("SDL init failed");
            }
        }
        SDL3.SDL_SetRenderLogicalPresentation(_renderer, _windowWidth, _windowHeight, SDL_RendererLogicalPresentation.SDL_LOGICAL_PRESENTATION_LETTERBOX);
    }

    public SDL_Texture* LoadTexture(SDL_Surface* surface)
    {
        var texture = SDL3.SDL_CreateTextureFromSurface(_renderer, surface);
        if (texture == null)
        {
            throw new Exception("Could not load texture ");
        }
        return texture;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        SDL3.SDL_RenderClear(_renderer);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetColor(Color color)
    {
        SDL3.SDL_SetRenderDrawColor(_renderer, color.R, color.G, color.B, color.A);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Present()
    {
        SDL3.SDL_RenderPresent(_renderer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void SetBackground(Color color)
    {
        SDL3.SDL_SetRenderDrawColor(_renderer, color.R, color.G, color.B, color.A);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderTexture(IntPtr texture, SDL_FRect source, SDL_FRect destination)
    {
        var src = source;
        var dst = destination;
        SDL3.SDL_RenderTexture(_renderer, (SDL_Texture*)texture, &src, &dst);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderTexture(IntPtr texture, SDL_FRect destination)
    {
        var dst = destination;
        SDL3.SDL_RenderTexture(_renderer, (SDL_Texture*)texture, null, &dst);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderFilledRectangle(SDL_FRect rect)
    {
        SDL3.SDL_RenderFillRect(_renderer, &rect);
    }

    /// <summary>
    /// Draws the rectangle outline
    /// for filled rectangle, use RenderFilledRectangle()
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RenderRectangle(SDL_FRect rect)
    {
        SDL3.SDL_RenderRect(_renderer, &rect);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsRunning()
    {
        SDL_Event e;
        while (SDL3.SDL_PollEvent(&e))
        {
            if (e.Type == SDL_EventType.SDL_EVENT_QUIT) return false;
        }
        return true;
    }
}