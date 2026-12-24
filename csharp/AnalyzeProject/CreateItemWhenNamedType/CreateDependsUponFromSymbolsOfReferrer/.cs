namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateDependsUponFromSymbolsOfReferrer;

using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._FormatIdentifierOfSymbol;

static class _ {
	internal static Func<IEnumerable<ISymbol>, IEnumerable<DependUpon>> CreateDependsUponFromSymbolsOfReferrer(
		ISymbol referrer
	) {
		return symbols => symbols
			.SelectMany(ExpandAndFilterTypes)
			.Select(CreateDependUponFromSymbol)
			.OfType<DependUpon>()
			.GroupDependsUponIntoHierarchy()
			.ToArray();

		IEnumerable<ISymbol> ExpandAndFilterTypes(
			ISymbol symbol
		) =>
			symbol is INamedTypeSymbol type
			? type.IsGenericType
				? [type.ConstructedFrom, ..type.TypeArguments]
				: type.IsAnonymousType
					? []
					: [type]
			: [symbol];

		DependUpon? CreateDependUponFromSymbol(
			ISymbol symbol
		) {
			return IsIdentifiableAndInSource()
				? AddAncestorHierarchyOfSymbol(
						symbol,
						new DependUpon(
							Identifier: FormatIdentifierOfSymbol(symbol),
							Items: []
						)
				)
				: null;

			bool IsIdentifiableAndInSource() =>
				!string.IsNullOrEmpty(symbol.MetadataName)
				&& HasLocationInSource(symbol);
		}

		DependUpon AddAncestorHierarchyOfSymbol(
			ISymbol symbol,
			DependUpon dependUpon
		) {
			return IsInOrSiblingOfReferrer()
				? dependUpon
				: AddAncestorHierarchyOfSymbol(
					symbol.ContainingSymbol,
					NestDependOnWhenContainedInExplicitSymbol()
				);

			bool IsInOrSiblingOfReferrer() =>
				symbol.ContainingSymbol == null
				|| symbol.ContainingSymbol == referrer
				|| IsSiblingOrHasAncestorSiblingOf(symbol)(referrer);

			DependUpon NestDependOnWhenContainedInExplicitSymbol() =>
				IsImplicitSymbol(symbol.ContainingSymbol)
				? dependUpon
				: new DependUpon(
					Identifier: FormatIdentifierOfSymbol(symbol.ContainingSymbol),
					Items: [dependUpon]
				);
		}
	}

	private static bool HasLocationInSource(
		ISymbol symbol
	) =>
		symbol.Locations.Any(location => location.IsInSource);

	private static System.Func<ISymbol, bool> IsSiblingOrHasAncestorSiblingOf(
		ISymbol subject
	) {
		return IsSiblingOrHasAncestorSibling;

		bool IsSiblingOrHasAncestorSibling(
			ISymbol potentialSibling)
		{
			return HasNoSiblingsWithSameName() && (IsSibling() || HasAncestorSibling());

			bool HasNoSiblingsWithSameName() =>
				potentialSibling is not INamespaceOrTypeSymbol namespaceOrType
				|| namespaceOrType.GetMembers().All(IsSubjectOrHasDifferentName);

			bool IsSibling() =>
				subject.ContainingSymbol == potentialSibling.ContainingSymbol;

			bool HasAncestorSibling() =>
				potentialSibling.ContainingSymbol != null
				&& IsSiblingOrHasAncestorSibling(potentialSibling.ContainingSymbol);
		}

		bool IsSubjectOrHasDifferentName(
			ISymbol otherSymbol
		) =>
			otherSymbol == subject
			|| otherSymbol.MetadataName != subject.MetadataName;
	}

	private static bool IsImplicitSymbol(
		ISymbol symbol
	) => symbol switch {
		INamespaceSymbol namespaceSymbol => namespaceSymbol.IsGlobalNamespace,
		IModuleSymbol => true,
		_ => false
	};
}