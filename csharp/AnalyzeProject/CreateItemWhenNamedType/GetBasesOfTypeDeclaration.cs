namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;

static class _GetBasesOfTypeDeclaration {
	internal static IEnumerable<ITypeSymbol> GetBasesOfTypeDeclaration(
		INamedTypeSymbol type
	) {
		return GetTypesWithTypeArguments().Concat(GetTypeParameters());

		IEnumerable<ITypeSymbol> GetTypesWithTypeArguments() {
			if (type.BaseType is not null)
				yield return type.BaseType;

			foreach (var @interface in type.Interfaces)
				yield return @interface;
		}

		IEnumerable<ITypeSymbol> GetTypeParameters() =>
			type.TypeParameters.SelectMany(typeParameter => typeParameter.ConstraintTypes);
	}
}
