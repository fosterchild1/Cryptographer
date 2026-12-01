using Cryptographer.Classes;

namespace Cryptographer.Decoders
{
    public class Reverse : IDecoder
    {
        public List<string> Decrypt(string input, StringInfo info, string _)
        {           
            char[] letters = input.ToCharArray();
            Array.Reverse(letters);
            string output = new(letters);

            return new() { output };
        }

        public double CalculateProbability(string input, StringInfo info)
        {
            return 0.5;
        }

        public string Name => "Reverse";
		public KeyLevel RequiredKey => KeyLevel.NotKeyed;
		public bool IsFallback => true;
    }
}
