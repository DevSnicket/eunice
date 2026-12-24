namespace DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml;

using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._IndentLines;

static class _FormatKeyValueLinesMapping
{
	internal static IEnumerable<string> FormatKeyValueLinesMapping(
		string key,
		IReadOnlyList<string> valueLines
	) {
		return valueLines switch {
			[] => [],
			[var singleLine] => WithoutBlock(singleLine),
			_ => WithBlock(valueLines)
		};

		IEnumerable<string> WithoutBlock(
			string value
		) =>
			[key + ": " + value];

		IEnumerable<string> WithBlock(
			IEnumerable<string> lines
		) =>
			[key + ":", ..IndentLines(lines)];
	}
}
