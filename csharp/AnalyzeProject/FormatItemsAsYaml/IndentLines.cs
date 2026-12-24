namespace DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml;

static class _IndentLines
{
	internal static IEnumerable<string> IndentLines(
		IEnumerable<string> lines
	) =>
		lines.Select(line => "  " + line);
}
