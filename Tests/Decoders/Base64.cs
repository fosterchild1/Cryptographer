using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class Base64Tests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new Base64().Decrypt;
		protected override List<string> Inputs => new() {
			"SSBIb3BlIHRoaXMgdGVzdCBwYXNzZXMuIFJGQyA0NjQ4IQ==",
			"Tm8gcGFkZGluZyBwbHo",
		};
		protected override List<string> ExpectedOutputs => new() {
			"I Hope this test passes. RFC 4648!",
			"No padding plz",
		};
	}
}
