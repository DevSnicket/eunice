namespace DevSnicket.Eunice._ExecuteProgram;

using ExcludeFromCodeCoverageAttribute = System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverageAttribute;
using Assembly = System.Reflection.Assembly;

using static DevSnicket.Eunice._AnalyzeProject._;
using static DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath._;
using static DevSnicket.Eunice._ExecuteProgram._FormatHeaderComment._;
using static DevSnicket.Eunice._ExecuteProgram._ParseArgumentsAndInferFromDirectoryPath._;
using static DevSnicket.Eunice._ExecuteProgram._WriteNameAndVersion._;
using static DevSnicket.Eunice._WriteInteractiveInDirectoryPathWithYaml._;

using DevSnicket.Eunice._ExecuteProgram._ParseArgumentsAndInferFromDirectoryPath;
using DevSnicket.Eunice._ExecuteProgram._WriteNameAndVersion;

[ExcludeFromCodeCoverage]
static class _
{
	internal static async Task<int> Main(
		string[] arguments
	) {
		var version = Assembly.GetExecutingAssembly().GetName().Version!;

		WriteNameAndVersion(
			new Parameter(
				ResetColor: Console.ResetColor,
				SetForegroundColor: color => Console.ForegroundColor = color,
				Version: version,
				Write: Console.Write,
				WriteLine: Console.WriteLine
			)
		);

		return await (
			ParseArgumentsAndInferFromDirectoryPath(".", arguments) switch {
				ParsedArguments parsedArguments =>
					ExecuteProgramWithParsedArguments(parsedArguments, version),
				ParseError error =>
					WriteErrorAndReturnFailure(error.Value)
			}
		);
	}

	static Task<int> WriteErrorAndReturnFailure(
		string error
	) {
		Console.Error.WriteLine(error);

		return Task.FromResult(1);
	}

	static async Task<int> ExecuteProgramWithParsedArguments(
		ParsedArguments arguments,
		Version version
	) {
		Microsoft.Build.Locator.MSBuildLocator.RegisterDefaults();

		var (errors, yaml) =
			await CallAnalyzeProjectForProjectOrSolutionPath(
				arguments.FilePath,
				project => AnalyzeProject(arguments.MemberBehavior, project)
			);

		foreach (var error in errors)
			Console.Error.WriteLine(error);

		await WriteInteractiveInDirectoryPathWithYaml(
			".",
			[FormatHeaderComment(DateTime.Now, version), ..yaml]
		);

		return 0;
	}
}
