using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class ASCIITests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new ASCII().Decrypt;
		protected override List<string> Inputs => new() { 
			"100 67 111 100 101 32 65 83 67 73 73",
			"108 111 119 101 114 99 97 115 101 32 85 80 80 69 82 67 65 83 69 32 33 64 64 35 42 40 35 36 37",
		};
		protected override List<string> ExpectedOutputs => new() { 
			"dCode ASCII",
			"lowercase UPPERCASE !@@#*(#$%"
		};
	}
}
