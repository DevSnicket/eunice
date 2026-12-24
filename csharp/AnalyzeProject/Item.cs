namespace DevSnicket.Eunice._AnalyzeProject;

record Item(
	IReadOnlyCollection<DependUpon> DependsUpon,
	string Identifier,
	IReadOnlyList<Item> Items
);