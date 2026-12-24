namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateDependsUponFromSymbolsOfReferrer;

static class _GroupDependsUponIntoHierarchy {
	internal static IEnumerable<DependUpon> GroupDependsUponIntoHierarchy(
		this IEnumerable<DependUpon> dependsUpon
	) =>
		dependsUpon
		.GroupBy(dependUpon => dependUpon.Identifier)
		.Select(GroupDependsUponInIdentifierGroup)
		.OrderBy(dependUpon => dependUpon.Identifier);

	static DependUpon GroupDependsUponInIdentifierGroup(
		IGrouping<string, DependUpon> identifierGroup
	) =>
		new(
			Identifier:
				identifierGroup.Key,
			Items:
				identifierGroup.SelectMany(dependUpon => dependUpon.Items)
				.GroupDependsUponIntoHierarchy()
				.ToArray()
		);
}