using Bliss.Gameplay;

using var g = new GameHost(GamePlatformType.Desktop, GameOptions.Default());
g.Init();
while (g.IsRunning())
{
    g.Update();
    g.Render();
}
g.Close();