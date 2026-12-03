using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class Base32Tests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new Base32().Decrypt;
		protected override List<string> Inputs => new() {
			"MRBW6ZDFEBBGC43FGMZA====",
			"KBWGKYLTMUQG43ZAOBQWIZDJNZTSAORJL4XC4LRO",
		};
		protected override List<string> ExpectedOutputs => new() {
			"dCode Base32",
			"Please no padding :)_....",
		};
	}
}
