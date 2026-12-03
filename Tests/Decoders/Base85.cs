using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class Base85Tests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new Base85().Decrypt;
		protected override List<string> Inputs => new() {
			"A4(9GAKYMp@rGmhF!*bI6V0j/2'?gX+@9LXAN2O",
			"0JP790JP::0JP:90eb=:0eb=90eb=90ekC;0eb=90eb:80ek@:0JG180JP:9",
		};
		protected override List<string> ExpectedOutputs => new() {
			"dCode decodes ASCII85 or Base85",
			"010101110110101110101010111110101000110100010110",
		};
	}
}
