using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class EffectRenderSystem
{
    private readonly EffectManager EffectManager;

    public EffectRenderSystem(EffectManager effectManager)
    {
        EffectManager = effectManager;
    }

    public void Update(GameTime gameTime)
    {
        EffectManager.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        EffectManager.Draw(spriteBatch);
    }

    public void Clear()
    {
        EffectManager.Clear();
    }
}