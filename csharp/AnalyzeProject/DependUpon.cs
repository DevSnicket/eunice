namespace DevSnicket.Eunice._AnalyzeProject;

record DependUpon(
	string Identifier,
	IReadOnlyCollection<DependUpon> Items
);
