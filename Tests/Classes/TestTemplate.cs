using System;
using System.Collections.Generic;
using System.Globalization;
using Cryptographer;
using System.Text;

namespace Cryptographer.Tests.Classes
{
	[TestClass]
	public abstract class TestTemplate
	{
		protected abstract Func<string, StringInfo, string, List<string>> Decoder { get; }
		protected abstract List<string> Inputs { get; }
		protected abstract List<string> ExpectedOutputs { get; }

		[TestMethod]
		public void AssertTests() 
		{
			Assert.HasCount(Inputs.Count, ExpectedOutputs, "Input/Output count mismatch");

			int idx = 0;
			foreach (string input in Inputs) 
			{
				List<string> outputs = Decoder(input, new(input), "");

				// find expected output in the list of outputs
				string expected = ExpectedOutputs[idx++];
				bool success = false;
				foreach (string output in outputs) {
					if (output != expected) continue;
					success = true; 
					break;
				}

				if (outputs.Count == 1)
				{
					Assert.IsTrue(success, $"Failed to match input {input} with it's expected output {expected}, got {outputs[0]}");
				} else
				{
					Assert.IsTrue(success, $"Failed to match input {input} with it's expected output {expected}");
				}
			}
		}
	}
}
