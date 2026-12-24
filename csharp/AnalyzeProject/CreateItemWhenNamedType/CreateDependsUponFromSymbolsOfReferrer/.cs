// Copyright (c) 2020 Graham Dyson. All Rights Reserved. Unauthorized copying of this file, via any medium is strictly prohibited. Proprietary and confidential.
namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateDependsUponFromSymbolsOfReferrer;

using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._FormatIdentifierOfSymbol;

static partial class _
{
	internal static Func<IEnumerable<ISymbol>, IEnumerable<DependUpon>> CreateDependsUponFromSymbolsOfReferrer(
			ISymbol referrer)
	{
		IReadOnlyCollection<DependUpon> CreateDependsUponFromSymbols(
				IEnumerable<ISymbol> symbols)
		{
			return
				GroupDependsUponIntoHierarchy(
					symbols
					.SelectMany(GetWithTypesOfGenerics)
					.Select(CreateDependUponFromSymbol)
					.Where(dependUpon => dependUpon != null)
				)
				.ToArray();
		}

		return CreateDependsUponFromSymbols;

		IEnumerable<ISymbol> GetWithTypesOfGenerics(
				ISymbol symbol)
		{
			return symbol is INamedTypeSymbol type
					? type.IsGenericType
							? new[] { type.ConstructedFrom }.Concat(type.TypeArguments.Cast<ISymbol>())
							: type.IsAnonymousType
									? Enumerable.Empty<ISymbol>()
									: new[] { type }
					: new[] { symbol };
		}

		DependUpon CreateDependUponFromSymbol(
				ISymbol symbol)
		{
			var isIdentifiableAndInSource =
					symbol.MetadataName != ""
					&& HasLocationInSource(symbol);

			return isIdentifiableAndInSource
					? AddAncestorHierarchyOfSymbol(
							symbol,
							new DependUpon(
								Identifier: FormatIdentifierOfSymbol(symbol),
								Items: Array.Empty<DependUpon>()
              )
					)
					: null;
		}

		DependUpon AddAncestorHierarchyOfSymbol(
				ISymbol symbol,
				DependUpon dependUpon)
		{
			return symbol.ContainingSymbol == null
					? dependUpon
					: symbol.ContainingSymbol == referrer
							|| IsSiblingOrHasAncestorSiblingOf(symbol)(referrer)
							? dependUpon
							: AddAncestorHierarchyOfSymbol(
									symbol.ContainingSymbol,
									IsImplicitSymbol(symbol.ContainingSymbol)
											? dependUpon
											: new DependUpon(
												Identifier: FormatIdentifierOfSymbol(symbol.ContainingSymbol),
												Items: new[] { dependUpon }
											));
		}
	}

	private static bool HasLocationInSource(
			ISymbol symbol)
	{
		return symbol.Locations.Any(location => location.IsInSource);
	}

	private static System.Func<ISymbol, bool> IsSiblingOrHasAncestorSiblingOf(
			ISymbol subject)
	{
		bool IsSiblingOrHasAncestorSibling(
				ISymbol potentialSibling)
		{
			var noSiblingsWithSameName =
					potentialSibling is INamespaceOrTypeSymbol namespaceOrType
							? namespaceOrType.GetMembers().All(IsSubjectOrHasDifferentName)
							: true;

			var isSibling =
					subject.ContainingSymbol == potentialSibling.ContainingSymbol;

			var hasAncestorSibling =
					potentialSibling.ContainingSymbol != null
					&& IsSiblingOrHasAncestorSibling(potentialSibling.ContainingSymbol);

			return noSiblingsWithSameName && (isSibling || hasAncestorSibling);
		}

		bool IsSubjectOrHasDifferentName(
				ISymbol otherSymbol)
		{
			return otherSymbol == subject
					|| otherSymbol.MetadataName != subject.MetadataName;
		}

		return IsSiblingOrHasAncestorSibling;
	}

	private static bool IsImplicitSymbol(
			ISymbol symbol)
	{
		return symbol switch
		{
			INamespaceSymbol namespaceSymbol => namespaceSymbol.IsGlobalNamespace,
			IModuleSymbol => true,
			_ => false
		};
	}
}