using Cryptographer.Classes;
using Cryptographer.Utils;
using System.Text;

namespace Cryptographer.Decoders
{
	public class XOR : IDecoder
	{
		public List<string> Decrypt(string input, StringInfo info, string _) 
		{
			// XOR from 1-127, because >=128 would cause the 1st bit to be 1
			List<string> outputs = new(127);

			char[] xorOutput = new char[input.Length];
			for (int key = 1; key <= 127; key++) 
			{
				int idx = 0;
				foreach (char c in input)
				{
					xorOutput[idx++] = (char)(c ^ key);
				}

				outputs.Add(new(xorOutput));
			}

			return outputs;
		}

		private HashSet<char> importantChars = new() {'!', '"', '#', '$', '%', '&', '\'', '(', ')', '*', '+', ',', '-', '.', '/', ':', ';', '<', '=',
			'>', '?', '@', '[', '\\', ']', '^', '_', '`', '{', '|', '}', '~'};

		public double CalculateProbability(string input, StringInfo info)
		{
			double currentCount = info.Exists(importantChars);
			return Math.Pow(0.7, currentCount);
		}

		public string Name { get { return "XOR"; } }
		public KeyLevel RequiredKey { get { return KeyLevel.NotKeyed; } }
		public bool IsFallback { get { return true; } }
	}
}
