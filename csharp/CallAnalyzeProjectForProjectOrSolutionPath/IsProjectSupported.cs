namespace DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath;

static class _IsProjectSupported
{
	internal static bool IsProjectSupported(
		Project project
	) =>
		project.MetadataReferences.Count > 0;
}
