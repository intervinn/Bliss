using System.Runtime.CompilerServices;
using SDL;

namespace Bliss.Graphics.Extensions;

public static class RectangleExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static unsafe bool CollidesWith(this SDL_FRect a, SDL_FRect b)
    {
        return SDL3.SDL_HasRectIntersectionFloat(&a, &b);
    }
}