using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class BaconianTests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new Baconian().Decrypt;
		protected override List<string> Inputs => new() {
			"AAABB AAABA ABBAB AAABB AABAA AAAAB AAAAA AAABA ABBAB ABBAA",
			"00001 00000 00010 01101 01100 01000 01100 00000 10000 10110 00011 00100 00010 01101 00011 00100",
			"01011 01000 10101 00100 01001 01000 10101 00100 01011 10100 10101 00100 01011 01110 10101 00100 01011 10100 01010 00100",
		};
		protected override List<string> ExpectedOutputs => new() {
			"DCODEBACON",
			"BACONINARYDECODE",
			"LIVEJIVELUVELOVELUKE"
		};
	}
}
