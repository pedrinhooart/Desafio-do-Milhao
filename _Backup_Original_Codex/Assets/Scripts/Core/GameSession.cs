using System;
using UnityEngine;

namespace DesafioDoMilhao
{
    /// <summary>Owns all durable game rules and state. UI and world call this class, never mutate saves directly.</summary>
    public sealed class GameSession : MonoBehaviour
    {
        private SaveService saveService;
        public SavedGame Data { get; private set; }
        public event Action Changed;

        public bool HasSave => saveService != null && saveService.Exists;
        public bool HasStarted => Data != null && Data.started;
        public AvatarAppearance Avatar => Data.avatar;

        private void Awake()
        {
            saveService = new SaveService();
            Data = saveService.Load();
        }

        public void SetAvatar(AvatarAppearance appearance)
        {
            Data.avatar = appearance?.Copy() ?? new AvatarAppearance();
            Save();
            Changed?.Invoke();
        }

        public void BeginJourney(AvatarAppearance appearance)
        {
            Data = new SavedGame
            {
                started = true,
                avatar = appearance?.Copy() ?? new AvatarAppearance(),
                worldX = 90f
            };
            Save();
            Changed?.Invoke();
        }

        public void ContinueJourney()
        {
            Data.EnsureIntegrity();
            Changed?.Invoke();
        }

        public void SetWorldPosition(float sourceX, bool saveNow = false)
        {
            if (!HasStarted) return;
            Data.worldX = Mathf.Clamp(sourceX, 12f, GameCatalog.WorldWidth - 16f);
            if (saveNow) Save();
        }

        public bool IsStageCompleted(int category, int stage) => Data.completed[GameCatalog.FlatIndex(category, stage)];
        public bool IsStageUnlocked(int category, int stage) => stage <= Data.progress[category];
        public int GetProgress(int category) => Data.progress[category];

        public bool CompleteCorrectAnswer(int category, int stage)
        {
            var flat = GameCatalog.FlatIndex(category, stage);
            if (Data.completed[flat]) return false;

            Data.completed[flat] = true;
            Data.progress[category] = Mathf.Max(Data.progress[category], stage + 1);
            Data.correctCount++;
            Data.score += 100 * (stage + 1);
            Data.coins += 20 * (stage + 1);
            Data.prize = GameCatalog.Prizes[Mathf.Min(Data.correctCount - 1, GameCatalog.Prizes.Length - 1)];
            Save();
            Changed?.Invoke();
            return true;
        }

        public bool OpenChest(string chestId, int reward)
        {
            if (Data.openedChests.Contains(chestId)) return false;
            Data.openedChests.Add(chestId);
            Data.coins += reward;
            Save();
            Changed?.Invoke();
            return true;
        }

        public bool IsChestOpen(string chestId) => Data.openedChests.Contains(chestId);

        public bool TryOpenFinalChest()
        {
            if (Data.correctCount < GameCatalog.Prizes.Length) return false;
            Data.finalChestOpened = true;
            Data.prize = GameCatalog.Prizes[GameCatalog.Prizes.Length - 1];
            Save();
            Changed?.Invoke();
            return true;
        }

        public void SetSoundEnabled(bool enabled)
        {
            Data.soundEnabled = enabled;
            Save();
            Changed?.Invoke();
        }

        public void Save()
        {
            if (Data == null) return;
            saveService.Save(Data);
        }

        private void OnApplicationPause(bool pause) { if (pause) Save(); }
        private void OnApplicationQuit() => Save();
    }
}
