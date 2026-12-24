namespace DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml;

using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._FormatDependsUponMapping._;
using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._FormatKeyValueLinesMapping;
using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._QuoteIdentifier;
using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._SequenceBlockEntryFromLines._;

static class _
{
	internal static IEnumerable<string> FormatItemsAsYaml(
		IEnumerable<Item> items
	) =>
		items.SelectMany(item => SequenceBlockEntryFromLines(FormatItem(item)));

	static IReadOnlyList<string> FormatItem(
		Item item
	) {
		string[] mappingLines = [
			..FormatDependsUponMapping(item.DependsUpon),
			..FormatChildItemsMapping(item.Items)
		];

		var identifier = QuoteIdentifier(item.Identifier);

		return mappingLines.Length == 0
			? [identifier]
			: ["id: " + identifier, ..mappingLines];
	}

	static IEnumerable<string> FormatChildItemsMapping(
		IReadOnlyList<Item> items
	) {
		return FormatKeyValueLinesMapping("items", GetValueLines());

		IReadOnlyList<string> GetValueLines() =>
			items switch {
				[] => [],
				[var item] => FormatItem(item),
				_ => FormatItemsAsYaml(items).ToArray()
			};
	}
}
