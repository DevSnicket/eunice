namespace DevSnicket.Eunice;

using Assembly = System.Reflection.Assembly;
using StreamReader = System.IO.StreamReader;

static class _ReadTextFromEmbedded
{
	internal static Task<string> ReadTextFromEmbedded(
		IEnumerable<string> names
	) =>
		ReadTextFromResourceName(
			string.Join(".", ["DevSnicket", "Eunice", ..names])
		);

	static async Task<string> ReadTextFromResourceName(
		string resourceName
	) {
		await using var stream =
			Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
			?? throw new ArgumentException($"Embedded resource \"{resourceName}\" was not found.", nameof(resourceName));

		using var streamReader = new StreamReader(stream);

		return await streamReader.ReadToEndAsync();
	}
}
