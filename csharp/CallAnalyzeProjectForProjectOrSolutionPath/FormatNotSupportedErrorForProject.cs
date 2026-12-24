namespace DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath;

static class _FormatNotSupportedErrorForProject
{
	internal static string FormatNotSupportedErrorForProject(
		Project project
	) =>
		$"Project {project.Name} not analysed as it loaded with no metadata references.";
}
