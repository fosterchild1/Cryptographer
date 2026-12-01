using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class ASCIIShiftTests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new ASCIIShift().Decrypt;
		protected override List<string> Inputs => new() {
			"Tijgu!cz!2",
			"Vszz}.Vw.9?@E",
		};
		protected override List<string> ExpectedOutputs => new() { 
			"Shift by 1",
			"Hello Hi +127"
		};
	}
}
