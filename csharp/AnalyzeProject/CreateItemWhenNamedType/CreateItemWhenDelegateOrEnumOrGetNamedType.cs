namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;

using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateDependsUponFromSymbolsOfReferrer._;

readonly union ItemOfDelegateOrEnumOrOtherNamedType(
	ItemOfDelegateOrEnum,
	NamedTypeNotOfDelegateOrEnum
);

record ItemOfDelegateOrEnum(Item Value);
record NamedTypeNotOfDelegateOrEnum(INamedTypeSymbol Value);

internal static class _CreateItemWhenDelegateOrEnumOrGetNamedType {
	internal static ItemOfDelegateOrEnumOrOtherNamedType? CreateItemWhenDelegateOrEnumOrGetNamedType(
		ISymbol symbol
	) =>
		symbol is INamedTypeSymbol namedType
		? CreateItemWhenDelegateOrEnum(namedType) is { } item
			? new ItemOfDelegateOrEnum(item)
			: new NamedTypeNotOfDelegateOrEnum(namedType)
		: null;

	static Item? CreateItemWhenDelegateOrEnum(
		INamedTypeSymbol namedType
	) {
		return WhenDelegate() ?? WhenEnum();

		Item? WhenDelegate() =>
			namedType.DelegateInvokeMethod is { } method
			? FromDelegateInvokeMethod(method)
			: null;

		Item FromDelegateInvokeMethod(
			IMethodSymbol method
		) =>
			new(
				DependsUpon:
					CreateDependsUponFromSymbolsOfReferrer(namedType)(
						method.Parameters
						.Select(parameter => parameter.Type)
						.Append(method.ReturnType)
					)
					.ToArray(),
				Identifier:
					method.ContainingType.MetadataName,
				Items:
					[]
			);

		Item? WhenEnum() =>
			namedType.EnumUnderlyingType is null
			? null
			: new(
				DependsUpon: [],
				Identifier: namedType.Name,
				Items: []
			);
	}
}