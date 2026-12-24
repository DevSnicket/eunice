namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._GetSymbolsReferencedByMember;

using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._GetSymbolsReferencedByMember._GetNamesUsedInSyntaxReference;

static class _ {
	internal static IEnumerable<ISymbol> GetSymbolsReferencedByMember(
		Func<SyntaxNode, ISymbol?> getSymbolFromSyntaxNode,
		ISymbol member
	) {
		return
			GetTypesWithoutDeclaringSyntaxFromMember(member)
			.Concat(GetTypesDeclaredInSyntax())
			.Select(GetElementTypeWhenArray)
			.OfType<ISymbol>()
			.Where(IsRelevant);

		IEnumerable<ISymbol?> GetTypesDeclaredInSyntax() =>
			member.DeclaringSyntaxReferences
			.SelectMany(GetNamesUsedInSyntaxReference)
			.Select(getSymbolFromSyntaxNode);
	}

	static IEnumerable<ISymbol> GetTypesWithoutDeclaringSyntaxFromMember(
		ISymbol member
	) =>
		member switch {
			IEventSymbol @event => [@event.Type],
			IFieldSymbol field => [field.Type],
			_ => []
		};

	static ISymbol? GetElementTypeWhenArray(
		ISymbol? symbol
	) =>
		symbol is IArrayTypeSymbol array
		? GetElementTypeWhenArray(array.ElementType)
		: symbol;

	static bool IsRelevant(
		ISymbol symbol
	) =>
		symbol
			is not ILocalSymbol
			and not IMethodSymbol { MethodKind: MethodKind.LocalFunction }
			and not IParameterSymbol
			and not IPropertySymbol { ContainingType.IsAnonymousType: true }
			and not { Kind: SymbolKind.RangeVariable };
}
