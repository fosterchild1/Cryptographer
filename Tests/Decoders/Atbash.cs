using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class AtbashTests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new Atbash().Decrypt;
		protected override List<string> Inputs => new() {
			"wXlwv wvxibkg Zgyzhs",
			"ivevihv zokszyvg 12341234",
		};
		protected override List<string> ExpectedOutputs => new() {
			"dCode decrypt Atbash",
			"reverse alphabet 12341234"
		};
	}
}
