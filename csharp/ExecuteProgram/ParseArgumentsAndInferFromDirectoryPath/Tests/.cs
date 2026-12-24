namespace DevSnicket.Eunice._ExecuteProgram._ParseArgumentsAndInferFromDirectoryPath;

using Path = System.IO.Path;
using Xunit;

using static DevSnicket.Eunice._ExecuteProgram._ArgumentNames;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;
using static DevSnicket.Eunice._ExecuteProgram._ParseArgumentsAndInferFromDirectoryPath._;

public class Tests
{
	[Theory]
	[MemberData(nameof(TestCases))]
	public void TestArgumentAndExpected(
		string[] arguments,
		string directoryPath,
		object expected
	) =>
		Assert.Equal(
			((ParsedArgumentsOrError)expected).Value,
			ParseArgumentsAndInferFromDirectoryPath(directoryPath, arguments).Value
		);

	public static IEnumerable<object[]> TestCases
	{
		get {
			const string projectOrSolutionFileNotFoundOrSpecifiedError =
				"The current directory does not contain a single C# project or solution file, specify the filename or path.";

			return
				new (string[] Arguments, string DirectoryPath, ParsedArgumentsOrError Expected)[] {
					(
						[],
						GetPathFromNames("Other"),
						new ParseError(projectOrSolutionFileNotFoundOrSpecifiedError)
					),
					(
						[],
						GetPathFromNames("MultipleProjects"),
						new ParseError(projectOrSolutionFileNotFoundOrSpecifiedError)
					),
					(
						[],
						GetPathFromNames("MultipleSolutions"),
						new ParseError(projectOrSolutionFileNotFoundOrSpecifiedError)
					),
					(
						[],
						GetPathFromNames("SingleProject"),
						new ParsedArguments(
							FilePath: GetPathFromNames("SingleProject", "SingleProject.csproj"),
							MemberBehavior: new None()
						)
					),
					(
						[],
						GetPathFromNames("SingleProjectAndSingleSolution"),
						new ParsedArguments(
							FilePath: GetPathFromNames("SingleProjectAndSingleSolution", "SingleSolution.sln"),
							MemberBehavior: new None()
						)
					),
					(
						[],
						GetPathFromNames("SingleSolution"),
						new ParsedArguments(
							FilePath: GetPathFromNames("SingleSolution", "SingleSolution.sln"),
							MemberBehavior: new None()
						)
					),
					(
						["filePathArgument"],
						GetPathFromNames("Other"),
						new ParsedArguments(
							FilePath: "filePathArgument",
							MemberBehavior: new None()
						)
					),
					(
						[Members, "filePathArgument"],
						GetPathFromNames("Other"),
						new ParsedArguments(
							FilePath: "filePathArgument",
							MemberBehavior: new Level()
						)
					),
					(
						["filePathArgument"],
						GetPathFromNames("SingleProject"),
						new ParsedArguments(
							FilePath: "filePathArgument",
							MemberBehavior: new None()
						)
					)
				}
				.Select(
					testCase =>
						new [] {
							testCase.Arguments,
							testCase.DirectoryPath,
							testCase.Expected
						});
		}
	}

	static string GetPathFromNames(
		params string[] names
	) =>
		Path.Join(
			[
				..Enumerable.Repeat("..", 4),
				"ExecuteProgram",
				"ParseArgumentsAndInferFromDirectoryPath",
				"Tests",
				"TestCases",
				..names
			]
		);
}
