using GUMProject.Setups;
using Microsoft.Xna.Framework;
using Scripts.Game;
using System;

namespace GUMProject.Screens
{
    partial class GameSceneUI : IUpdateScreen, ILevelScreen, IClockScreen
    {
        private InventorySetup InventorySetup;
        private Level Level;
        private GameClock GameClock;
        partial void CustomInitialize()
        {
            InventorySetup = new();
        }
        public void FetchLevel(Level level)
        {
            Level = level;
        }
        public void FetchClock(GameClock gameClock)
        {
            //GameClock = gameClock;
        }
        private void SetSlotFromLevel()
        {
            // LevelState levelStateHistory = Level.CurrentLevelState;
            // InventoryManager currentInventoryData = levelStateHistory.InventoryManager;

            // for(int i = 0; i < 3; i++)
            // {
            //     string item = InventoryManager.ObjectIdToString(currentInventoryData.PlayerItems[i].Id);
            //     GameSceneHUDInstance.InventoryMenuInstance.Slot(i).SetSlotToItem(item, InventorySetup.GetItemDef(item));
            // }
            
        }
        public void Update(GameTime gametime)
        {
            SetSlotFromLevel();
            GameSceneHUDInstance.LevelTitleMenuInstance.LevelTitleText = $"{Level.Name}";
            GameSceneHUDInstance.InventoryMenuInstance.HandleKeyboardInput();

            //GameSceneHUDInstance.TimeMenuInstance.TimeText = GameClock.ClockString;
            //GameSceneHUDInstance.EnemyCounterMenuInstance.EnemyCounterText = $"{Level.CurrentLevelState.GridPointer.GetEnemyCount()}";

        }


    }
}
