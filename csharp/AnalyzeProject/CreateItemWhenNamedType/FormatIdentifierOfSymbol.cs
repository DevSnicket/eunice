namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;

using static DevSnicket.Eunice._AnalyzeProject._GetIdentifierOfAssembly;

static class _FormatIdentifierOfSymbol {
	internal static string FormatIdentifierOfSymbol(
		ISymbol symbol
	) {
		return symbol switch {
			IAssemblySymbol assembly =>
				GetIdentifierOfAssembly(assembly),
			_ =>
				symbol.MetadataName + FormatIdentifierSuffix()
		};

		string FormatIdentifierSuffix() =>
			symbol switch {
				IMethodSymbol method => FormatIdentifierSuffixOfMethod(method),
				_ => ""
			};
	}

	static string FormatIdentifierSuffixOfMethod(
		IMethodSymbol method
	) {
		return method.ContainingType.GetMembers().Any(IsOverload)
			? FormatParameters(method.Parameters)
			: "";

		bool IsOverload(
			ISymbol member
		) =>
			member is IMethodSymbol siblingMethod
			&& siblingMethod != method
			&& siblingMethod.MetadataName == method.MetadataName;
	}

	static string FormatParameters(
		IReadOnlyCollection<IParameterSymbol> parameters
	) {
		return parameters.Count == 0
			? ""
			: $"({FormatParameterItems()})";

		string FormatParameterItems() =>
			string.Join(",", parameters.Select(FormatTypeOfParameter));
	}

	static string FormatTypeOfParameter(
		IParameterSymbol parameter
	) =>
		FormatType(parameter.Type);

	static string FormatType(
		ITypeSymbol type
	) =>
		type switch
		{
			IArrayTypeSymbol array =>
				$"{FormatType(array.ElementType)}[]",
			_ =>
				FormatQualifiedName(type)
		};

	static string FormatQualifiedName(
		ISymbol symbol
	) {
		return $"{FormatQualifiedNameOfContainingSymbol()}.{symbol.MetadataName}";

		string FormatQualifiedNameOfContainingSymbol() =>
			string.IsNullOrEmpty(symbol.MetadataName)
			? symbol.ContainingAssembly.Name
			: FormatQualifiedName(symbol);
	}
}