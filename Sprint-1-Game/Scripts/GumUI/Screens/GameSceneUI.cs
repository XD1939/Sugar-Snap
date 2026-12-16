using GUMProject.Setups;
using Microsoft.Xna.Framework;
using Scripts.Game;
using System;

namespace GUMProject.Screens
{
    partial class GameSceneUI : IUpdateScreen, ILevelScreen, IClockScreen
    {
        private Level Level;
        private InventorySetup InventorySetup = new();
        private GameClock GameClock;
        partial void CustomInitialize()
        {
        }
        public void FetchLevel(Level level)
        {
            Level = level;
        }
        public void FetchClock(GameClock gameClock)
        {
            GameClock = gameClock;
        }
        private void SetSlotFromLevel()
        {
            Inventory playerInventory = Level.Player.Get<Inventory>();

            for (int i = 0; i < 3; i++)
            {
                Entity entity = Level.EntityManager.GetEntity(playerInventory.GetItem(i));
                if (entity == null)
                {
                    GameSceneHUDInstance.InventoryMenuInstance.Slot(i).SetSlotToEmpty();
                    continue;
                }

                EntityType entityType = entity.EntityType;
                string item = EntityTypeExtensions.ToCsvToken(entityType);
                GameSceneHUDInstance.InventoryMenuInstance.Slot(i).SetSlotToItem(item, InventorySetup.GetItemDef(item));
            }
        }
        public void Update(GameTime gametime)
        {
            SetSlotFromLevel();
            GameSceneHUDInstance.LevelTitleMenuInstance.LevelTitleText = $"{Level.Name}";
            GameSceneHUDInstance.InventoryMenuInstance.HandleKeyboardInput();

            GameSceneHUDInstance.TimeMenuInstance.TimeText = GameClock.ClockString;
            GameSceneHUDInstance.EnemyCounterMenuInstance.EnemyCounterText = $"{Level.EntityManager.EnemyCount()}";

        }


    }
}
