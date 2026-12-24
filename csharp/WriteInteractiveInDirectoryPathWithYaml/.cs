namespace DevSnicket.Eunice._WriteInteractiveInDirectoryPathWithYaml;

using File = System.IO.File;
using Path = System.IO.Path;
using Task = System.Threading.Tasks.Task;

using static DevSnicket.Eunice._ReadTextFromEmbedded;

static class _
{
	internal static async Task WriteInteractiveInDirectoryPathWithYaml(
		string directoryPath,
		IEnumerable<string> yaml
	) {
		var html =
			await ReadTextFromEmbedded(
				[
					"WriteInteractiveInDirectoryPathWithYaml",
					"index.html"
				]
			);

		await File.WriteAllTextAsync(
			Path.Join(directoryPath, "eunice.html"),
			FormatTemplateHtml()
		);

		string FormatTemplateHtml() =>
			html
			.Replace("yamlLiteralPlaceholder", GetStringLiteral(yaml))
			.Replace("areDependenciesOfAncestorsIncludedPlaceholder", "false")
			.Replace("isInferStacksEnabledLiteralPlaceholder", "true");
	}

	static string GetStringLiteral(
		IEnumerable<string> lines
	) =>
		AddQuoteDelimiters(EscapeQuotes(string.Join("\\n", lines)));

	static string EscapeQuotes(
		string value
	) =>
		value.Replace("\"", "\\\"");

	static string AddQuoteDelimiters(
		string value
	) =>
		"\"" + value + "\"";
}
