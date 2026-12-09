using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Scripts.GameComponents;

public class TextRenderSystem
{
    private readonly UIFontAtlas UIFontAtlas;
    private SpriteFont Font;
    private readonly int tileWidth;
    private readonly int tileHeight;
    private readonly Vector2 offset;
    private EntityManager EntityManager;

    public TextRenderSystem(
        EntityManager entityManager,
        UIFontAtlas uIFontAtlas,
        int tileWidth,
        int tileHeight,
        Vector2 offset)
    {
        this.EntityManager = entityManager;
        this.UIFontAtlas = uIFontAtlas;
        this.tileWidth = tileWidth;
        this.tileHeight = tileHeight;
        this.offset = offset;
        Font = UIFontAtlas.GetFont("DungeonFont");
    }


    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (Entity entity in EntityManager.GetAllEntities())
        {
            Transform transform = entity.Get<Transform>();
            Point coord = transform.Coord;

            List<Entity> entities = EntityManager
                .GetEntitiesAt(coord)
                .ToList();

            float totalHeight = 0;

            foreach (Entity currentEntity in entities)
            {
                string text = GetEntityType(currentEntity);
                Vector2 textSize = Font.MeasureString(text);
                Vector2 scale = ScaleText(textSize);

                totalHeight += textSize.Y * scale.Y;
            }

            float currentY = coord.Y * tileHeight + offset.Y
                + (tileHeight - totalHeight) / 2;

            foreach (Entity currentEntity in entities)
            {
                string text = GetEntityType(currentEntity);
                Color color = GetEntityColor(currentEntity);

                Vector2 textSize = Font.MeasureString(text);
                Vector2 scale = ScaleText(textSize);

                float scaledWidth = textSize.X * scale.X;
                float scaledHeight = textSize.Y * scale.Y;

                Vector2 position = new Vector2(
                    coord.X * tileWidth + offset.X
                        + (tileWidth - scaledWidth) / 2,
                    currentY
                );

                spriteBatch.DrawString(
                    Font,
                    text,
                    position,
                    color,
                    0f,
                    Vector2.Zero,
                    scale,
                    SpriteEffects.None,
                    1.0f
                );

                currentY += scaledHeight;
            }
        }
    }

    private Vector2 ScaleText(Vector2 textSize)
    {
        float scale;
        if (tileWidth / textSize.X <= tileHeight / textSize.Y)
        {
            scale = tileWidth / textSize.X;
        }
        else
        {
            scale = tileHeight / textSize.Y;
        }
        return new Vector2(scale, scale);
    }
    private string GetEntityType(Entity entity)
    {


        if (entity.EntityType == EntityType.Empty)
            return "Empty";
        if (entity.EntityType == EntityType.Bugs)
            return "Bugs";
        if (entity.EntityType == EntityType.VineSeed)
            return "VineSeed";
        if (entity.EntityType == EntityType.PumpkinSeed)
            return "PumpkinSeed";
        if (entity.EntityType == EntityType.Rock)
            return "Rock";
        if (entity.EntityType == EntityType.Player)
            return "Player";
        if (entity.EntityType == EntityType.BlueLizard)
            return "BlueLizard";
        if (entity.EntityType == EntityType.RedLizard)
            return "RedLizard";
        if (entity.EntityType == EntityType.Skeleton)
            return "Skeleton";
        if (entity.EntityType == EntityType.Warlock)
            return "Warlock";
        if (entity.EntityType == EntityType.Bat)
            return "Bat";
        if (entity.EntityType == EntityType.Frog)
            return "Frog";
        if (entity.EntityType == EntityType.Zombie)
            return "Zombie";
        if (entity.EntityType == EntityType.Wall)
            return "Wall";
        if (entity.EntityType == EntityType.Bomb)
            return "Bomb";
        if (entity.EntityType == EntityType.Door)
            return "Door";
        if (entity.EntityType == EntityType.Key)
            return "Key";
        if (entity.EntityType == EntityType.Pumpkin)
            return "Pumpkin";
        if (entity.EntityType == EntityType.Vine)
            return "Vine";

        return "Entity";
    }

    private Color GetEntityColor(Entity entity)
    {
        if (entity.EntityType == EntityType.Bugs)
            return Color.Beige;
        if (entity.EntityType == EntityType.VineSeed)
            return Color.Coral;
        if (entity.EntityType == EntityType.PumpkinSeed)
            return Color.Wheat;
        if (entity.EntityType == EntityType.Rock)
            return Color.Yellow;
        if (entity.EntityType == EntityType.Player)
            return Color.Gold;
        if (entity.EntityType == EntityType.BlueLizard)
            return Color.Blue;
        if (entity.EntityType == EntityType.RedLizard)
            return Color.Red;
        if (entity.EntityType == EntityType.Skeleton)
            return Color.White;
        if (entity.EntityType == EntityType.Warlock)
            return Color.Purple;
        if (entity.EntityType == EntityType.Bat)
            return Color.BlueViolet;
        if (entity.EntityType == EntityType.Frog)
            return Color.Azure;
        if (entity.EntityType == EntityType.Zombie)
            return Color.DarkGreen;
        if (entity.EntityType == EntityType.Wall)
            return Color.DarkRed;
        if (entity.EntityType == EntityType.Bomb)
            return Color.Cyan;
        if (entity.EntityType == EntityType.Door)
            return Color.BlanchedAlmond;
        if (entity.EntityType == EntityType.Key)
            return Color.Gold;
        if (entity.EntityType == EntityType.Pumpkin)
            return Color.Orange;
        if (entity.EntityType == EntityType.Vine)
            return Color.Green;

        return Color.White;
    }
}
