namespace DevSnicket.Eunice._WriteInteractiveInDirectoryPathWithYaml;

using File = System.IO.File;
using Path = System.IO.Path;
using Assembly = System.Reflection.Assembly;
using Xunit;

using static DevSnicket.Eunice._WriteInteractiveInDirectoryPathWithYaml._;

public class Tests
{
	[Fact]
	public async Task WritesWithYamlOfMultipleLinesContainingQuotes()
	{
		var directoryPath =
			Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

		DeleteWhenExists("eunice.html");

		await WriteInteractiveInDirectoryPathWithYaml(
			directoryPath,
			[
				"test yaml file contents",
				"on multiple lines with a quote character \""
			]
		);

		var actual =
			await File.ReadAllTextAsync(Path.Join(directoryPath, "eunice.html"));

		Assert.Contains(
			"\"test yaml file contents\\non multiple lines with a quote character \\\"\"",
			actual
		);
	}

	static void DeleteWhenExists(
		string path
	) {
		if (File.Exists(path))
			File.Delete(path);
	}
}
