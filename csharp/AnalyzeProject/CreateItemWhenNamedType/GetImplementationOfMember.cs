namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;

static class _GetImplementationOfMember {
	internal static ISymbol? GetImplementationOfMember(
		ISymbol member
	) =>
		member switch {
			IFieldSymbol { AssociatedSymbol: IPropertySymbol } =>
				null,
			IMethodSymbol method =>
				GetImplementationOfMethod(method),
			_ =>
				member
		};

	static ISymbol? GetImplementationOfMethod(
		IMethodSymbol method
	) {
		return IsRelevant()
			? method.PartialImplementationPart ?? method
			: null;

		bool IsRelevant() =>
			!method.IsImplicitlyDeclared
			&& !IsEventOrProperty(method.AssociatedSymbol);
	}

	static bool IsEventOrProperty(
		ISymbol? symbol
	) =>
		symbol is IEventSymbol or IPropertySymbol;
}
