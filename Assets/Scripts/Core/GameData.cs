using System;
using System.Collections.Generic;
using UnityEngine;

namespace DesafioDoMilhao
{
    [Serializable]
    public class AvatarAppearance
    {
        public string nickname = "";
        public string className = "Explorador";
        public string pose = "Parado";
        public int hair;
        public int hairColor;
        public int eyes;
        public int expression;
        public int beard;
        public int skin = 1;
        public int shirt;
        public int pants;
        public int boots;
        public int armor;
        public int hat;
        public int glasses;
        public int backpack;
        public int helmet;
        public int special;

        public AvatarAppearance Copy()
        {
            return JsonUtility.FromJson<AvatarAppearance>(JsonUtility.ToJson(this));
        }

        public void RestoreDefaults()
        {
            var clean = new AvatarAppearance();
            nickname = clean.nickname; className = clean.className; pose = clean.pose;
            hair = clean.hair; hairColor = clean.hairColor; eyes = clean.eyes; expression = clean.expression;
            beard = clean.beard; skin = clean.skin; shirt = clean.shirt; pants = clean.pants; boots = clean.boots;
            armor = clean.armor; hat = clean.hat; glasses = clean.glasses; backpack = clean.backpack;
            helmet = clean.helmet; special = clean.special;
        }

        public void ApplyClassLook()
        {
            if (className == "Guerreiro") { armor = 2; helmet = 1; }
            else if (className == "Mago") { armor = 3; hat = 2; }
            else if (className == "Cientista") { glasses = 2; helmet = 2; special = 3; }
            else { armor = 0; helmet = 0; hat = 1; }
        }
    }

    [Serializable]
    public class SavedGame
    {
        /// <summary>Versão do formato. Saves antigos (ou sem o campo) são migrados em EnsureIntegrity.</summary>
        public const int CurrentVersion = 1;
        public int version = CurrentVersion;
        public bool started;
        public AvatarAppearance avatar = new AvatarAppearance();
        public float worldX = 90f;
        public int coins;
        public int score;
        public int prize;
        public int correctCount;
        public int[] progress = new int[GameCatalog.CategoryCount];
        public bool[] completed = new bool[GameCatalog.TotalQuestions];
        public List<string> openedChests = new List<string>();
        public bool finalChestOpened;
        public bool soundEnabled = true;

        public void EnsureIntegrity()
        {
            // Migração: versões anteriores à atual usam o mesmo layout de campos; apenas a versão é atualizada.
            // Novas versões do formato devem adicionar aqui a conversão a partir de 'version'.
            if (version < CurrentVersion) version = CurrentVersion;

            avatar ??= new AvatarAppearance();
            avatar.nickname ??= ""; avatar.className ??= GameCatalog.Classes[0]; avatar.pose ??= "Parado";
            if (progress == null || progress.Length != GameCatalog.CategoryCount) progress = new int[GameCatalog.CategoryCount];
            var completedValid = completed != null && completed.Length == GameCatalog.TotalQuestions;
            if (!completedValid) completed = new bool[GameCatalog.TotalQuestions];
            openedChests ??= new List<string>();
            openedChests.RemoveAll(string.IsNullOrEmpty);
            for (var i = 0; i < progress.Length; i++) progress[i] = Mathf.Clamp(progress[i], 0, GameCatalog.StagesPerCategory);
            worldX = Mathf.Clamp(worldX, 12f, GameCatalog.WorldWidth - 16f);
            coins = Mathf.Max(0, coins);
            score = Mathf.Max(0, score);

            if (completedValid)
            {
                // As fases concluídas são a fonte da verdade: acertos e desbloqueios são derivados delas.
                var total = 0;
                for (var category = 0; category < GameCatalog.CategoryCount; category++)
                    for (var stage = 0; stage < GameCatalog.StagesPerCategory; stage++)
                        if (completed[GameCatalog.FlatIndex(category, stage)])
                        {
                            total++;
                            progress[category] = Mathf.Max(progress[category], stage + 1);
                        }
                correctCount = total;
            }
            correctCount = Mathf.Clamp(correctCount, 0, GameCatalog.TotalQuestions);
            prize = finalChestOpened ? GameCatalog.Prizes[GameCatalog.Prizes.Length - 1] : GameProgression.PrizeFor(correctCount);
        }
    }

    [Serializable]
    public class QuestionData
    {
        public string prompt;
        public string[] answers;
        public int correctIndex;
        public QuestionData(string prompt, string a, string b, string c, string d, int correctIndex)
        {
            this.prompt = prompt;
            answers = new[] { a, b, c, d };
            this.correctIndex = correctIndex;
        }
    }

    [Serializable]
    public class CategoryData
    {
        public string name, icon, color, region, description;
        public int portalX;
        public QuestionData[] questions;
        public CategoryData(string name, string icon, string color, string region, string description, int portalX, QuestionData[] questions)
        {
            this.name = name; this.icon = icon; this.color = color; this.region = region; this.description = description;
            this.portalX = portalX; this.questions = questions;
        }
    }

    [Serializable]
    public class RegionData
    {
        public string name, sky, ground;
        public int start, end;
        public RegionData(string name, int start, int end, string sky, string ground)
        { this.name = name; this.start = start; this.end = end; this.sky = sky; this.ground = ground; }
    }

    public static class GameCatalog
    {
        public const int CategoryCount = 7;
        public const int StagesPerCategory = 5;
        public const int TotalQuestions = CategoryCount * StagesPerCategory;
        public const int WorldWidth = 4180;
        public static readonly int[] Prizes = { 1000, 2000, 5000, 10000, 20000, 30000, 50000, 100000, 250000, 500000, 1000000 };
        public static readonly string[] StageNames = { "Iniciante", "Aprendiz", "Explorador", "Especialista", "Mestre" };
        public static readonly string[] Classes = { "Explorador", "Guerreiro", "Mago", "Cientista" };
        public static readonly string[] Hair = { "Curto", "Longo", "Espetado", "Cacheado" };
        public static readonly string[] HairColor = { "Castanho", "Ruivo", "Loiro", "Grisalho", "Roxo", "Azul" };
        public static readonly string[] Eyes = { "Clássicos", "Grandes", "Sonolentos" };
        public static readonly string[] Expression = { "Sorriso", "Sério", "Surpreso" };
        public static readonly string[] Beard = { "Nenhuma", "Barba", "Bigode" };
        public static readonly string[] Skin = { "Clara", "Média", "Morena", "Escura", "Profunda" };
        public static readonly string[] Shirt = { "Azul", "Vermelha", "Verde", "Roxa" };
        public static readonly string[] Pants = { "Escura", "Marrom", "Azul" };
        public static readonly string[] Boots = { "Couro", "Pretas", "Douradas" };
        public static readonly string[] Armor = { "Nenhuma", "Leve", "Placas", "Mística" };
        public static readonly string[] Hat = { "Nenhum", "Aba", "Capuz", "Coroa" };
        public static readonly string[] Glasses = { "Nenhum", "Redondos", "Visor" };
        public static readonly string[] Backpack = { "Nenhuma", "Mochila", "Capa" };
        public static readonly string[] Helmet = { "Nenhum", "Elmo", "Tecnológico" };
        public static readonly string[] Special = { "Nenhum", "Estrela", "Cristal", "Engrenagem" };

        public static readonly CategoryData[] Categories =
        {
            new CategoryData("Geografia", "○", "#57986b", "Floresta da Geografia", "Países, continentes e paisagens.", 790, new[]
            {
                new QuestionData("Qual é a capital da Argentina?", "Lima", "Buenos Aires", "Santiago", "Bogotá", 1),
                new QuestionData("Qual é o maior oceano do planeta?", "Índico", "Atlântico", "Pacífico", "Ártico", 2),
                new QuestionData("Em qual continente fica o Egito?", "África", "Ásia", "Europa", "Oceania", 0),
                new QuestionData("Qual linha divide a Terra em hemisférios Norte e Sul?", "Greenwich", "Trópico de Câncer", "Equador", "Círculo Polar", 2),
                new QuestionData("Qual país possui a maior área territorial?", "Canadá", "China", "Rússia", "Brasil", 2)
            }),
            new CategoryData("Matemática", "÷", "#9e80bd", "Templo da Matemática", "Números, formas e raciocínio.", 1490, new[]
            {
                new QuestionData("Quanto é 8 × 7?", "48", "54", "56", "64", 2),
                new QuestionData("Quantos lados tem um hexágono?", "5", "6", "7", "8", 1),
                new QuestionData("Quanto é 25% de 200?", "25", "40", "50", "75", 2),
                new QuestionData("Qual é a área de um quadrado de lado 9?", "18", "36", "81", "90", 2),
                new QuestionData("Se 3x + 5 = 20, quanto vale x?", "3", "5", "7", "9", 1)
            }),
            new CategoryData("História", "Ω", "#b88057", "Ruínas da História", "Civilizações e acontecimentos.", 2190, new[]
            {
                new QuestionData("Qual civilização construiu as pirâmides de Gizé?", "Romana", "Egípcia", "Maia", "Grega", 1),
                new QuestionData("Em que ano começou a Independência do Brasil?", "1500", "1789", "1822", "1889", 2),
                new QuestionData("Quem foi o primeiro imperador do Brasil?", "Dom Pedro I", "Dom Pedro II", "Tiradentes", "Getúlio Vargas", 0),
                new QuestionData("A queda da Bastilha ocorreu em qual revolução?", "Industrial", "Francesa", "Russa", "Gloriosa", 1),
                new QuestionData("Em que século começou a Primeira Guerra Mundial?", "XVIII", "XIX", "XX", "XXI", 2)
            }),
            new CategoryData("Ciências", "∆", "#4eaaa7", "Laboratório da Ciência", "Vida, matéria e universo.", 2890, new[]
            {
                new QuestionData("Qual planeta é conhecido como Planeta Vermelho?", "Vênus", "Marte", "Júpiter", "Saturno", 1),
                new QuestionData("Qual gás as plantas absorvem na fotossíntese?", "Oxigênio", "Hélio", "Gás carbônico", "Nitrogênio", 2),
                new QuestionData("Qual elemento tem símbolo Au?", "Alumínio", "Ouro", "Prata", "Argônio", 1),
                new QuestionData("Qual órgão bombeia sangue pelo corpo?", "Pulmão", "Fígado", "Coração", "Rim", 2),
                new QuestionData("Quem formulou as três leis do movimento?", "Newton", "Darwin", "Curie", "Fleming", 0)
            }),
            new CategoryData("Português", "§", "#ab6393", "Biblioteca da Língua Portuguesa", "Gramática, leitura e literatura.", 3590, new[]
            {
                new QuestionData("Qual palavra está escrita corretamente?", "Excessão", "Exceção", "Esceção", "Exceçãum", 1),
                new QuestionData("Qual é o plural de 'cidadão'?", "Cidadões", "Cidadãos", "Cidadães", "Cidadãoses", 1),
                new QuestionData("Qual destas palavras é um verbo?", "Bonito", "Correr", "Casa", "Azul", 1),
                new QuestionData("Quem escreveu 'Dom Casmurro'?", "Machado de Assis", "José de Alencar", "Clarice Lispector", "Carlos Drummond", 0),
                new QuestionData("Em 'Ela cantou lindamente', 'lindamente' é:", "Substantivo", "Artigo", "Advérbio", "Pronome", 2)
            }),
            new CategoryData("Tecnologia", "≡", "#608bd0", "Vila do Conhecimento", "Computadores e mundo digital.", 380, new[]
            {
                new QuestionData("Qual dispositivo é usado para digitar?", "Monitor", "Teclado", "Caixa de som", "Impressora", 1),
                new QuestionData("Qual unidade básica representa 0 ou 1?", "Pixel", "Bit", "Byte", "Hertz", 1),
                new QuestionData("O que significa a sigla WWW?", "World Wide Web", "Web World Wire", "Wide World Window", "World Web Work", 0),
                new QuestionData("Qual componente executa instruções do computador?", "CPU", "Mouse", "Tela", "Microfone", 0),
                new QuestionData("Qual protocolo é usado em páginas web seguras?", "FTP", "SMTP", "HTTPS", "USB", 2)
            }),
            new CategoryData("Conhecimentos Gerais", "☼", "#d0a34f", "Vila do Conhecimento", "Um pouco de cada saber.", 535, new[]
            {
                new QuestionData("Quantos dias tem uma semana?", "5", "6", "7", "8", 2),
                new QuestionData("Qual é a moeda oficial do Brasil?", "Peso", "Real", "Euro", "Dólar", 1),
                new QuestionData("Qual instrumento mede a temperatura?", "Bússola", "Termômetro", "Barômetro", "Régua", 1),
                new QuestionData("Qual é o maior mamífero vivo?", "Elefante", "Girafa", "Baleia-azul", "Hipopótamo", 2),
                new QuestionData("Qual estrela ilumina a Terra durante o dia?", "Sirius", "Lua", "Sol", "Vênus", 2)
            })
        };

        public static readonly RegionData[] Regions =
        {
            new RegionData("VILA DO CONHECIMENTO", 0, 680, "#70b2cf", "#608d53"),
            new RegionData("FLORESTA DA GEOGRAFIA", 680, 1380, "#7fb6a6", "#468354"),
            new RegionData("TEMPLO DA MATEMÁTICA", 1380, 2080, "#9d9abd", "#716e8a"),
            new RegionData("RUÍNAS DA HISTÓRIA", 2080, 2780, "#c4a37e", "#98745d"),
            new RegionData("LABORATÓRIO DA CIÊNCIA", 2780, 3480, "#78b6bb", "#558c88"),
            new RegionData("BIBLIOTECA DA LÍNGUA PORTUGUESA", 3480, 4180, "#ab8dac", "#755a79")
        };

        public static int FlatIndex(int category, int stage) => category * StagesPerCategory + stage;
        /// <summary>Formato brasileiro (R$ 1.000.000) sem depender de dados de cultura da plataforma.</summary>
        public static string Money(int value) => "R$ " + value.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture).Replace(',', '.');
        public static Color ColorFromHex(string hex) => ColorUtility.TryParseHtmlString(hex, out var color) ? color : Color.white;
    }
}
