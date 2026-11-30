namespace DesafioDoMilhao
{
    /// <summary>
    /// Símbolos usados pela interface. Todos existem na fonte padrão do TextMeshPro (LiberationSans SDF);
    /// emojis e símbolos como ◀ ▶ ✦ ✓ não existem nela e apareceriam como quadrados vazios.
    /// Para trocar a iconografia (por exemplo, por sprites), altere apenas este arquivo.
    /// </summary>
    public static class UIGlyphs
    {
        public const string Left = "◄";
        public const string Right = "►";
        public const string Up = "▲";
        public const string Ornament = "♦";
        public const string Check = "√";
        public const string Current = "►";
        public const string Pending = "·";
        public const string Completed = "●";
        public const string Open = "○";
        public const string Locked = "■";
        public const string Sound = "♪";
        public const string Pause = "II";

        public static string Title(string text) => $"{Ornament} {text} {Ornament}";

        /// <summary>Ícone de cada região do mapa, na ordem de GameCatalog.Regions.</summary>
        public static readonly string[] RegionIcons = { "♦", "♣", "∑", "Ω", "∆", "§" };
    }
}
