using SDL;

namespace Bliss.Gameplay;

public sealed class GameOptions
{
    public required SDL_Keycode[] Keys4K { get; set; }
    
    public static GameOptions Default()
    {
        return new GameOptions()
        {
            Keys4K = [SDL_Keycode.SDLK_H, SDL_Keycode.SDLK_J, SDL_Keycode.SDLK_L, SDL_Keycode.SDLK_SEMICOLON]
        };
    }
}