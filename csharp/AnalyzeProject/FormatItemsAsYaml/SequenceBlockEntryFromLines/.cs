namespace DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._SequenceBlockEntryFromLines;

using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._IndentLines;

static class _
{
	internal static IEnumerable<string> SequenceBlockEntryFromLines(
		IReadOnlyList<string> lines
	) =>
		lines switch {
			[] => [],
			[var head, ..] => ["- " + head, ..IndentLines(lines.Skip(1))]
		};
}
