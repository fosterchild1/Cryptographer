using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class Base62Tests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new Base62().Decrypt;
		protected override List<string> Inputs => new() {
			"1s7clbwoqkA03eDJ3bGUXcWeQo0Ki8eu70UpcTAgV7jok9QON",
			"TQqvWT4SNrv3jKyt",
		};
		protected override List<string> ExpectedOutputs => new() {
			"https://www.dcode.fr/base62-encoding",
			"I Don't know",
		};
	}
}
