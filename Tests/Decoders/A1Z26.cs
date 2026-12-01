using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class A1Z26Tests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new A1Z26().Decrypt;
		protected override List<string> Inputs => new() { 
			"20-5-19-20-0-20-8-9-19", 
			"1 2 3 4 5 6 7 8 0 26 24 3 22 2 14 13 0 8 5 12 12 15"
		};

		protected override List<string> ExpectedOutputs => new() {
			"TEST THIS", 
			"abcdefgh zxcvbnm hello" 
		};
	}
}
