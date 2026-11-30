using System;
using System.Collections.Generic;

namespace DesafioDoMilhao.Editor
{
    /// <summary>
    /// Verificações das regras de jogo sobre dados em memória (catálogo, progressão, recompensas e integridade
    /// do save). Não usam APIs nativas do Unity, por isso também podem rodar fora do Editor.
    /// Executadas pelo menu "Desafio do Milhão > Validar projeto".
    /// </summary>
    public static class GameRulesChecks
    {
        public static List<string> Run()
        {
            var failures = new List<string>();
            void Check(bool condition, string message) { if (!condition) failures.Add(message); }

            // Catálogo
            Check(GameCatalog.Categories.Length == GameCatalog.CategoryCount, "Quantidade de categorias inválida.");
            Check(GameCatalog.TotalQuestions == 35, "O jogo deve ter 35 perguntas.");
            Check(GameCatalog.Regions.Length == 6, "O mundo deve ter 6 regiões.");
            Check(string.Join(",", GameCatalog.Prizes) == "1000,2000,5000,10000,20000,30000,50000,100000,250000,500000,1000000", "Escada de prêmios diferente da original.");
            foreach (var category in GameCatalog.Categories)
            {
                Check(category.questions != null && category.questions.Length == GameCatalog.StagesPerCategory, "Categoria com número inválido de fases: " + category.name);
                if (category.questions == null) continue;
                foreach (var question in category.questions)
                    Check(question.answers != null && question.answers.Length == 4 && question.correctIndex >= 0 && question.correctIndex < 4, "Questão inválida: " + question.prompt);
            }
            Check(GameCatalog.Money(1000000) == "R$ 1.000.000", "Formatação monetária incorreta: " + GameCatalog.Money(1000000));
            Check(GameCatalog.Money(0) == "R$ 0", "Formatação de R$ 0 incorreta: " + GameCatalog.Money(0));

            // Escada de prêmios
            Check(GameProgression.PrizeFor(0) == 0, "Sem acertos o prêmio deve ser R$ 0.");
            Check(GameProgression.PrizeFor(1) == 1000, "O primeiro acerto vale R$ 1.000.");
            Check(GameProgression.PrizeFor(11) == 1000000, "O 11º acerto alcança R$ 1.000.000.");
            Check(GameProgression.PrizeFor(35) == 1000000, "Acertos além da escada mantêm o prêmio máximo.");

            // Progressão e recompensas
            var data = NewGame();
            Check(GameProgression.IsStageUnlocked(data, 0, 0), "A primeira fase deve começar desbloqueada.");
            Check(!GameProgression.IsStageUnlocked(data, 0, 1), "A segunda fase deve começar bloqueada.");
            Check(!GameProgression.CompleteStage(data, 0, 1), "Não pode concluir fase bloqueada.");
            Check(GameProgression.CompleteStage(data, 0, 0), "Deveria concluir a primeira fase.");
            Check(data.score == 100 && data.coins == 20 && data.prize == 1000 && data.correctCount == 1, $"Recompensa da fase 1 incorreta (pontos {data.score}, moedas {data.coins}, prêmio {data.prize}).");
            Check(GameProgression.IsStageUnlocked(data, 0, 1), "Concluir a fase 1 deve desbloquear a fase 2.");
            Check(!GameProgression.CompleteStage(data, 0, 0), "Repetir uma fase não pode conceder recompensa.");
            Check(data.score == 100 && data.coins == 20 && data.correctCount == 1, "Recompensa duplicada concedida.");
            Check(!GameProgression.CompleteStage(data, 9, 0) && !GameProgression.CompleteStage(data, 0, 7), "Índices inválidos devem ser rejeitados.");
            Check(GameProgression.CompleteStage(data, 0, 1) && data.score == 300 && data.coins == 60 && data.prize == 2000, "Recompensa da fase 2 incorreta.");

            // Baús
            Check(GameProgression.OpenChest(data, "chest-610", 25) && data.coins == 85, "Baú deveria conceder 25 moedas.");
            Check(!GameProgression.OpenChest(data, "chest-610", 25) && data.coins == 85, "Baú aberto não pode pagar de novo.");

            // Grande Baú: exige 11 acertos
            var final = NewGame();
            Check(!GameProgression.OpenFinalChest(final), "Grande Baú não pode abrir sem 11 acertos.");
            CompleteFirst(final, 10);
            Check(final.correctCount == 10 && !GameProgression.CanOpenFinalChest(final), "Com 10 acertos o Grande Baú segue fechado.");
            CompleteFirst(final, 11);
            Check(final.correctCount == 11 && GameProgression.OpenFinalChest(final) && final.finalChestOpened && final.prize == 1000000, "Com 11 acertos o Grande Baú deve abrir com R$ 1.000.000.");
            CompleteFirst(final, GameCatalog.TotalQuestions);
            Check(final.correctCount == GameCatalog.TotalQuestions && final.score == GameCatalog.CategoryCount * 1500, $"Concluir tudo deve somar 35 acertos e {GameCatalog.CategoryCount * 1500} pontos (obtido {final.score}).");

            // Integridade/migração do save
            var legacy = new SavedGame { version = 0, started = true, completed = new bool[GameCatalog.TotalQuestions], progress = null, correctCount = 99, openedChests = null, avatar = null, worldX = -50f };
            legacy.completed[GameCatalog.FlatIndex(2, 0)] = true;
            legacy.completed[GameCatalog.FlatIndex(2, 1)] = true;
            legacy.EnsureIntegrity();
            Check(legacy.version == SavedGame.CurrentVersion, "Migração não atualizou a versão.");
            Check(legacy.avatar != null && legacy.openedChests != null && legacy.progress.Length == GameCatalog.CategoryCount, "Campos ausentes não foram recriados.");
            Check(legacy.correctCount == 2 && legacy.progress[2] == 2 && legacy.prize == 2000, $"Acertos/desbloqueios não foram reconciliados (acertos {legacy.correctCount}, progresso {legacy.progress[2]}, prêmio {legacy.prize}).");
            Check(legacy.worldX >= 12f, "Posição fora do mundo não foi corrigida.");
            var truncated = new SavedGame { started = true, completed = new bool[3], correctCount = 4 };
            truncated.EnsureIntegrity();
            Check(truncated.completed.Length == GameCatalog.TotalQuestions && truncated.correctCount == 4, "Save com lista de fases corrompida não deve zerar os acertos.");

            return failures;
        }

        private static SavedGame NewGame()
        {
            var data = new SavedGame { started = true };
            data.EnsureIntegrity();
            return data;
        }

        /// <summary>Conclui fases em ordem (categoria a categoria) até atingir 'target' acertos.</summary>
        private static void CompleteFirst(SavedGame data, int target)
        {
            for (var category = 0; category < GameCatalog.CategoryCount && data.correctCount < target; category++)
                for (var stage = 0; stage < GameCatalog.StagesPerCategory && data.correctCount < target; stage++)
                    GameProgression.CompleteStage(data, category, stage);
        }

        /// <summary>Símbolos que a interface usa e que precisam existir na fonte do TextMeshPro.</summary>
        public static string InterfaceGlyphs()
        {
            var glyphs = new HashSet<char>();
            void Add(string text) { foreach (var c in text) if (c > 127) glyphs.Add(c); }
            Add(UIGlyphs.Left + UIGlyphs.Right + UIGlyphs.Up + UIGlyphs.Ornament + UIGlyphs.Check + UIGlyphs.Current + UIGlyphs.Pending + UIGlyphs.Completed + UIGlyphs.Open + UIGlyphs.Locked + UIGlyphs.Sound);
            foreach (var icon in UIGlyphs.RegionIcons) Add(icon);
            foreach (var category in GameCatalog.Categories) { Add(category.icon); Add(category.name); Add(category.region); Add(category.description); }
            foreach (var region in GameCatalog.Regions) Add(region.name);
            Add("×¤←→↑—·çãõáéíóúâêôàÁÉÍÓÚÂÊÔÃÕÇ∑");
            return new string(new List<char>(glyphs).ToArray());
        }
    }
}
