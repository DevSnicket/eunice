namespace DevSnicket.Eunice._ExecuteProgram._ParseArgumentsAndInferFromDirectoryPath;

using Directory = System.IO.Directory;

using DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;
using static DevSnicket.Eunice._ExecuteProgram._ArgumentNames;

readonly union ParsedArgumentsOrError(ParsedArguments, ParseError);

record ParsedArguments(
	string FilePath,
	MemberBehavior MemberBehavior
);

record ParseError(string Value);

static class _
{
	internal static ParsedArgumentsOrError ParseArgumentsAndInferFromDirectoryPath(
		string directoryPath,
		string[] arguments
	) {
		var filePath =
			arguments.LastOrDefault(argument => argument != Members)
			?? InferFileNameWhenInDirectoryPath(directoryPath);

		return filePath is null ?
			new ParseError(
				"The current directory does not contain a single C# project or solution file, specify the filename or path."
			)
			:
			new ParsedArguments(
				FilePath: filePath,
				MemberBehavior: GetMemberBehavior()
			);

		MemberBehavior GetMemberBehavior() =>
			arguments.Contains(Members)
			? new Level()
			: new None();
	}

	static string? InferFileNameWhenInDirectoryPath(
		string directoryPath
	) =>
		fileExtensions
		.Select(extension => GetFileNameInDirectoryPathWhenSingleExistsWithExtension(directoryPath, extension))
		.FirstOrDefault(fileName => fileName is not null);

	static readonly string[] fileExtensions = ["sln", "csproj"];

	static string? GetFileNameInDirectoryPathWhenSingleExistsWithExtension(
		string directoryPath,
		string extension
	) =>
		Directory.EnumerateFiles(directoryPath, "*." + extension)
		.Take(2)
		.ToArray() switch {
			[var filePath] => filePath,
			_ => null
		};
}
