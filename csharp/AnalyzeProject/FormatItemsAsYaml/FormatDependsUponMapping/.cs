namespace DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._FormatDependsUponMapping;

using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._FormatKeyValueLinesMapping;
using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._QuoteIdentifier;
using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._SequenceBlockEntryFromLines._;

static class _
{
	internal static IEnumerable<string> FormatDependsUponMapping(
		IReadOnlyCollection<DependUpon> dependsUpon
	) =>
		FormatKeyValueLinesMapping(
			"dependsUpon",
			FormatDependsUpon(dependsUpon)
		);

	static IReadOnlyList<string> FormatDependsUpon(
		IReadOnlyCollection<DependUpon> dependsUpon
	) =>
		dependsUpon.Count == 1
		? FormatDependUpon(dependsUpon.Single())
		: dependsUpon
			.SelectMany(dependUpon => SequenceBlockEntryFromLines(FormatDependUpon(dependUpon)))
			.ToArray();

	static IReadOnlyList<string> FormatDependUpon(
		DependUpon dependUpon
	) {
		var identifier = QuoteIdentifier(dependUpon.Identifier);

		return dependUpon.Items.Count == 0
			? [identifier]
			: ["id: " + identifier, ..FormatDependUponItemsMapping(dependUpon.Items)];
	}

	static IEnumerable<string> FormatDependUponItemsMapping(
		IReadOnlyCollection<DependUpon> items
	) =>
		FormatKeyValueLinesMapping(
			"items",
			FormatDependsUpon(items)
		);
}
