namespace Bliss.Gameplay;

public interface ITicker : IDisposable
{
    public void Init(GameHost host);
    public void Update(float dt);
    public void Render();
    public new void Dispose();
}