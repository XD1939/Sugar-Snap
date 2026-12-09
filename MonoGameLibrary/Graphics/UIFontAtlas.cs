using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using System;
namespace Scripts.GameComponents;

public class UIFontAtlas
{
    private Dictionary<string, SpriteFont> FontMap;
    public UIFontAtlas()
    {
        FontMap = new Dictionary<string, SpriteFont>();
    }
    public static UIFontAtlas FromFile(ContentManager content, string fontName, string fileName)
    {
        UIFontAtlas atlas = new UIFontAtlas();
        if (!atlas.AddFont(fontName, content.Load<SpriteFont>(fileName)))
        {
            atlas.FontMap[fontName] = content.Load<SpriteFont>(fileName);
        }
        return atlas;
    }
    public bool AddFont(string fontName, SpriteFont spriteFont)
    {
        return FontMap.TryAdd(fontName, spriteFont);
    }
    public SpriteFont GetFont(string fontName)
    {
        if (!FontMap.TryGetValue(fontName, out SpriteFont spriteFont))
        {
            throw new ArgumentException($"{fontName} was not found");
        }
        return spriteFont;
    }
}