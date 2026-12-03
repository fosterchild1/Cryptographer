using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class Base58Tests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new Base58().Decrypt;
		protected override List<string> Inputs => new() {
			"9MNGGQDgFQDgCJ9aRu",
			"BRY4gLWraLCgBAwqrdrN8V",
		};
		protected override List<string> ExpectedOutputs => new() {
			"dCode Base 58",
			"Thank you dcode.",
		};
	}
}
