namespace LexiDrill
{
    public class Word
    {
        public string Name => Synonyms[0];
        public List<string> Synonyms = new List<string>();
        public List<string> Translates = new List<string>();
    }
}
