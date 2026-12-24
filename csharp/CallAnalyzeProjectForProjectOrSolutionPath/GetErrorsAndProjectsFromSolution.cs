namespace DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath;

using static DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath._FormatNotSupportedErrorForProject;
using static DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath._IsProjectSupported;

readonly union ErrorOrProject(Error, ProjectToAnalyze);

record Error(string Value);

record ProjectToAnalyze(Project Value);

static class _GetErrorsAndProjectsFromSolution
{
	internal static IEnumerable<ErrorOrProject> GetErrorsAndProjectsFromSolution(
		Solution solution
	) =>
		AnalyzeFirstOfEachAssemblyInSupportedProjects(
			solution.Projects.OrderBy(GetProjectDependencyIndexInSolution(solution))
		);

	static Func<Project, int> GetProjectDependencyIndexInSolution(
		Solution solution
	) {
		var orderedProjectIdentifiers =
			solution.GetProjectDependencyGraph().GetTopologicallySortedProjects().ToArray();

		return project => orderedProjectIdentifiers.IndexOf(project.Id);
	}

	static IEnumerable<ErrorOrProject> AnalyzeFirstOfEachAssemblyInSupportedProjects(
		IEnumerable<Project> projects
	) =>
		projects
		.GroupBy(project => project.AssemblyName)
		.SelectMany(group => AnalyzeFirstSupportedProject(group.ToArray()));

	static IEnumerable<ErrorOrProject> AnalyzeFirstSupportedProject(
		IReadOnlyCollection<Project> projects
	) =>
		projects.FirstOrDefault(IsProjectSupported) is { } supportedProject
		? [new ProjectToAnalyze(supportedProject)]
		: projects.Select<Project, ErrorOrProject>(project => new Error(FormatNotSupportedErrorForProject(project)));
}
