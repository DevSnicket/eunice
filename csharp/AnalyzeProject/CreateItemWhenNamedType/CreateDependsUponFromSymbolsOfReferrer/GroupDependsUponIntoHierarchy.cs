// Copyright (c) 2020 Graham Dyson. All Rights Reserved. Unauthorized copying of this file, via any medium is strictly prohibited. Proprietary and confidential.
namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateDependsUponFromSymbolsOfReferrer;

static partial class _
{
	internal static IEnumerable<DependUpon> GroupDependsUponIntoHierarchy(
		IEnumerable<DependUpon> dependsUpon)
	{
		return
			dependsUpon
			.GroupBy(dependUpon => dependUpon.Identifier)
			.Select(GroupDependsUponInIdentifierGroup)
			.OrderBy(dependUpon => dependUpon.Identifier);
	}

	static DependUpon GroupDependsUponInIdentifierGroup(
		IGrouping<string, DependUpon> identifierGroup)
	{
		return
			new DependUpon(
				Identifier:
					identifierGroup.Key,
				Items:
					GroupDependsUponIntoHierarchy(
						identifierGroup.SelectMany(dependUpon => dependUpon.Items)
					)
					.ToArray()
			);
	}
}