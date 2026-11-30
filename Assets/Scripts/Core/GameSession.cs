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
            var clamped = Mathf.Clamp(sourceX, 12f, GameCatalog.WorldWidth - 16f);
            var moved = Mathf.Abs(clamped - Data.worldX) >= 1f;
            Data.worldX = clamped;
            // O salvamento automático periódico só grava em disco quando o jogador realmente se deslocou.
            if (saveNow && moved) Save();
        }

        public bool IsStageCompleted(int category, int stage) => GameProgression.IsStageCompleted(Data, category, stage);
        public bool IsStageUnlocked(int category, int stage) => GameProgression.IsStageUnlocked(Data, category, stage);
        public int GetProgress(int category) => Data.progress[category];

        /// <summary>Registra o acerto e concede pontos/moedas/prêmio apenas na primeira conclusão da fase.</summary>
        public bool CompleteCorrectAnswer(int category, int stage) => CommitIf(GameProgression.CompleteStage(Data, category, stage));

        public bool OpenChest(string chestId, int reward) => CommitIf(GameProgression.OpenChest(Data, chestId, reward));

        public bool IsChestOpen(string chestId) => Data.openedChests.Contains(chestId);

        public bool CanOpenFinalChest => GameProgression.CanOpenFinalChest(Data);

        public bool TryOpenFinalChest() => CommitIf(GameProgression.OpenFinalChest(Data));

        private bool CommitIf(bool changed)
        {
            if (!changed) return false;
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
