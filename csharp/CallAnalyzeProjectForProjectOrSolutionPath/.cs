namespace DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath;

using Path = System.IO.Path;
using MSBuildWorkspace = Microsoft.CodeAnalysis.MSBuild.MSBuildWorkspace;

using static DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath._AddFailuresToErrorsFromWorkspaceEvent;
using static DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath._FormatNotSupportedErrorForProject;
using static DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath._GetErrorsAndProjectsFromSolution;
using static DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath._IsProjectSupported;

static class _
{
	internal static async Task<AnalysisResult> CallAnalyzeProjectForProjectOrSolutionPath(
		string projectOrSolutionPath,
		Func<Project, Task<AnalysisResult>> analyzeProject
	) {
		using var workspace = MSBuildWorkspace.Create();

		var addFailuresToErrors = AddFailuresToErrorsFromWorkspaceEvent(workspace);

		var errorsAndProjects =
			await GetErrorsAndProjectsFromProjectOrSolutionPathInWorkspace(workspace)(projectOrSolutionPath);

		var errorsAndYaml =
			await Task.WhenAll(
				errorsAndProjects.Select(
					errorOrProject =>
						errorOrProject switch {
							Error error =>
								Task.FromResult(new AnalysisResult(Errors: [error.Value], Yaml: [])),
							ProjectToAnalyze project =>
								analyzeProject(project.Value)
						}
				)
			);

		return addFailuresToErrors(
			new AnalysisResult(
				Errors: errorsAndYaml.SelectMany(result => result.Errors),
				Yaml: errorsAndYaml.SelectMany(result => result.Yaml)
			)
		);
	}

	static Func<string, Task<IEnumerable<ErrorOrProject>>> GetErrorsAndProjectsFromProjectOrSolutionPathInWorkspace(
		MSBuildWorkspace workspace
	) {
		return projectOrSolutionPath =>
			Path.GetExtension(projectOrSolutionPath) == ".sln"
			? FromSolutionPath(projectOrSolutionPath)
			: FromProjectPath(projectOrSolutionPath);

		async Task<IEnumerable<ErrorOrProject>> FromSolutionPath(
			string solutionPath
		) =>
			GetErrorsAndProjectsFromSolution(await workspace.OpenSolutionAsync(solutionPath));

		async Task<IEnumerable<ErrorOrProject>> FromProjectPath(
			string projectPath
		) {
			var project = await workspace.OpenProjectAsync(projectPath);

			return [
				IsProjectSupported(project)
				? new ProjectToAnalyze(project)
				: new Error(FormatNotSupportedErrorForProject(project))
			];
		}
	}
}
