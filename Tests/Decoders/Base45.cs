using Cryptographer.Decoders;
using Cryptographer.Tests.Classes;

namespace Tests.Decoders
{
	[TestClass]
	public sealed class Base45Tests : TestTemplate
	{
		protected override Func<string, StringInfo, string, List<string>> Decoder => new Base45().Decrypt;
		protected override List<string> Inputs => new() {
			"HUCV3EDZCSH8LQE0R6",
			"AVCRTC$FFE E7QD54EA44HECXZCAW6+EDT44LQERTC9KCQ44L.C5:7CECRTCHFEW$5I$55KCSUEB/DSUEZKEAEC4WD",
		};
		protected override List<string> ExpectedOutputs => new() {
			"dCode Base45",
			"did you know base45 is used by rfc? and qr... but not really",
		};
	}
}
