using SDL;

namespace Bliss.Graphics;

public sealed class Rectangle
{
    public static SDL_FRect Create(float x, float y, float width, float height)
    {
        return new SDL_FRect()
        {
            x = x,
            y = y,
            w = width,
            h = height
        };
    }
}