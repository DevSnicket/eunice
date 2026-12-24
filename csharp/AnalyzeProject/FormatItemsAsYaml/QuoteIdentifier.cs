namespace DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml;

static class _QuoteIdentifier
{
	internal static string QuoteIdentifier(
		string identifier
	) =>
		IsQuotationRequired(identifier)
		? "\"" + identifier + "\""
		: identifier;

	static bool IsQuotationRequired(
		string identifier
	) =>
		identifier is "null" or "Null" or "true" or "True" or "false" or "False";
}
