namespace DevSnicket.Eunice._CallAnalyzeProjectForProjectOrSolutionPath;

static class _AddFailuresToErrorsFromWorkspaceEvent
{
	internal static Func<AnalysisResult, AnalysisResult> AddFailuresToErrorsFromWorkspaceEvent(
		Workspace workspace
	) {
		List<string> workspaceFailures = [];

		AddEventHandler();

		return AddFailuresToErrors;

		void AddEventHandler() =>
			workspace.WorkspaceFailed += (_, event_) =>
				workspaceFailures.Add(event_.Diagnostic.Message);

		AnalysisResult AddFailuresToErrors(
			AnalysisResult result
		) =>
			new(
				Errors: workspaceFailures.Concat(result.Errors),
				Yaml: result.Yaml
			);
	}
}
