using UnityEngine;

namespace DesafioDoMilhao
{
    /// <summary>
    /// Regras de progressão, pontuação e recompensas. Opera apenas sobre <see cref="SavedGame"/>, sem depender
    /// de cena, interface ou disco; o <see cref="GameSession"/> chama estas regras e cuida de salvar e notificar.
    /// </summary>
    public static class GameProgression
    {
        public const int ScorePerStageLevel = 100;
        public const int CoinsPerStageLevel = 20;

        /// <summary>Acertos necessários para abrir o Grande Baú Dourado: um por degrau da escada de prêmios.</summary>
        public static int FinalChestRequirement => GameCatalog.Prizes.Length;

        public static int StageScore(int stage) => ScorePerStageLevel * (stage + 1);
        public static int StageCoins(int stage) => CoinsPerStageLevel * (stage + 1);

        /// <summary>Valor da escada de prêmios alcançado com a quantidade de acertos informada.</summary>
        public static int PrizeFor(int correctCount)
        {
            if (correctCount <= 0) return 0;
            return GameCatalog.Prizes[Mathf.Min(correctCount, GameCatalog.Prizes.Length) - 1];
        }

        public static bool IsValidStage(int category, int stage) =>
            category >= 0 && category < GameCatalog.CategoryCount && stage >= 0 && stage < GameCatalog.StagesPerCategory;

        public static bool IsStageUnlocked(SavedGame data, int category, int stage) =>
            IsValidStage(category, stage) && stage <= data.progress[category];

        public static bool IsStageCompleted(SavedGame data, int category, int stage) =>
            IsValidStage(category, stage) && data.completed[GameCatalog.FlatIndex(category, stage)];

        /// <summary>
        /// Registra um acerto. Retorna false (sem conceder nada) se a fase já estava concluída, se ainda está
        /// bloqueada ou se não existe — é isso que impede recompensas duplicadas.
        /// </summary>
        public static bool CompleteStage(SavedGame data, int category, int stage)
        {
            if (!IsStageUnlocked(data, category, stage) || IsStageCompleted(data, category, stage)) return false;
            data.completed[GameCatalog.FlatIndex(category, stage)] = true;
            data.progress[category] = Mathf.Max(data.progress[category], stage + 1);
            data.correctCount++;
            data.score += StageScore(stage);
            data.coins += StageCoins(stage);
            data.prize = Mathf.Max(data.prize, PrizeFor(data.correctCount));
            return true;
        }

        /// <summary>Abre um baú comum uma única vez; aberturas repetidas não concedem moedas.</summary>
        public static bool OpenChest(SavedGame data, string chestId, int reward)
        {
            if (string.IsNullOrEmpty(chestId) || data.openedChests.Contains(chestId)) return false;
            data.openedChests.Add(chestId);
            data.coins += Mathf.Max(0, reward);
            return true;
        }

        public static bool CanOpenFinalChest(SavedGame data) => data.correctCount >= FinalChestRequirement;

        public static bool OpenFinalChest(SavedGame data)
        {
            if (!CanOpenFinalChest(data)) return false;
            data.finalChestOpened = true;
            data.prize = GameCatalog.Prizes[GameCatalog.Prizes.Length - 1];
            return true;
        }
    }
}
