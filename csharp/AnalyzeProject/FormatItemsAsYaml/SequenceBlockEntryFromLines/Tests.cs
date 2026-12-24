namespace DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._SequenceBlockEntryFromLines;

using Xunit;

using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._SequenceBlockEntryFromLines._;

public class Tests
{
	// following behavior is impossible to recreate in file-system/integration test cases
	[Fact]
	public void BlockSequenceLinesOfEmpty() =>
		Assert.Equal<IEnumerable<string>>(
			[],
			SequenceBlockEntryFromLines([])
		);
}
