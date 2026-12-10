namespace Game.Scripts.GamePlay.Drop.DescriptionGenerator
{
    public static class TextGeneratorUtils
    {
        private static readonly string LoseColor = "#eb3d34";
        private static readonly string GainColor = "#6beb34";
        public static string LoseText(string text)
        {
            return $"<color={LoseColor}>{text}</color>";
        }

        public static string LoseTextStrikeThrough(string text)
        {
            return $"<s>{LoseText(text)}</s>";
        }

        public static string GainText(string text)
        {
            return $"<color={GainColor}>{text}</color>";
        }
        
    }
}