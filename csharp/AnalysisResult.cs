namespace DevSnicket.Eunice;

record AnalysisResult(
	IEnumerable<string> Errors,
	IEnumerable<string> Yaml
);
