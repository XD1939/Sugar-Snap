using Microsoft.Xna.Framework;

public class EntityMovementRenderSystem
{
    private readonly int TileWidth;
    private readonly int TileHeight;
    private readonly Vector2 Offset;
    private readonly float MovementDuration;

    public EntityMovementRenderSystem(
        int tileWidth,
        int tileHeight,
        Vector2 offset,
        float movementDuration = 0.15f)
    {
        TileWidth = tileWidth;
        TileHeight = tileHeight;
        Offset = offset;
        MovementDuration = movementDuration;
    }

    public void Update(Entity entity, GameTime gameTime)
    {
        Transform transform = entity.Get<Transform>();

        if (transform == null)
            return;

        SpriteTransform spriteTransform =
            entity.Get<SpriteTransform>();

        if (spriteTransform == null)
        {
            Vector2 position = CoordToScreen(transform.Coord);
            spriteTransform = new SpriteTransform(position);
            entity.Add(spriteTransform);
        }

        UpdateMovement(transform, spriteTransform, gameTime);
    }

    private void UpdateMovement(
        Transform transform,
        SpriteTransform spriteTransform,
        GameTime gameTime)
    {
        Vector2 target = CoordToScreen(transform.Coord);

        if (target != spriteTransform.TargetPosition)
        {
            spriteTransform.StartPosition = spriteTransform.Position;
            spriteTransform.TargetPosition = target;
            spriteTransform.MovementProgress = 0f;
            spriteTransform.IsMoving = true;
        }

        if (!spriteTransform.IsMoving)
            return;

        if (MovementDuration <= 0f)
        {
            spriteTransform.Position = target;
            spriteTransform.IsMoving = false;
            return;
        }

        spriteTransform.MovementProgress +=
            (float)gameTime.ElapsedGameTime.TotalSeconds /
            MovementDuration;

        float progress = MathHelper.Clamp(
            spriteTransform.MovementProgress, 0f, 1f);

        spriteTransform.Position = Vector2.Lerp(
            spriteTransform.StartPosition,
            spriteTransform.TargetPosition,
            progress);

        if (progress >= 1f)
        {
            spriteTransform.Position = spriteTransform.TargetPosition;
            spriteTransform.IsMoving = false;
        }
    }

    private Vector2 CoordToScreen(Point coord)
    {
        return Offset + new Vector2(
            coord.X * TileWidth + TileWidth / 2f,
            coord.Y * TileHeight + TileHeight / 2f);
    }

    public void Synchronize(Entity entity)
    {
        Transform transform = entity.Get<Transform>();

        if (transform == null)
            return;

        Vector2 position = CoordToScreen(transform.Coord);

        SpriteTransform spriteTransform =
            entity.Get<SpriteTransform>();

        if (spriteTransform == null)
        {
            entity.Add(new SpriteTransform(position));
            return;
        }

        spriteTransform.Position = position;
        spriteTransform.StartPosition = position;
        spriteTransform.TargetPosition = position;
        spriteTransform.MovementProgress = 0f;
        spriteTransform.IsMoving = false;
    }
}