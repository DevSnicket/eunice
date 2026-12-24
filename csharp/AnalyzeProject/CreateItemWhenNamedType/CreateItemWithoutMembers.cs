namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;

using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateDependsUponFromSymbolsOfReferrer._;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateItemWhenDelegateOrEnumOrGetNamedType;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._GetBasesOfTypeDeclaration;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._GetSymbolsReferencedByMember._;

static class _CreateItemWithoutMembers
{
	internal static Func<ISymbol, Item?> CreateItemWithoutMembers(
		Func<SyntaxNode, ISymbol?> getSymbolFromSyntaxNode
	) {
		return CreateItemWhenNamedType;

		Item? CreateItemWhenNamedType(
			ISymbol symbol
		) =>
			CreateItemWhenDelegateOrEnumOrGetNamedType(symbol) switch {
				null => null,
				ItemOfDelegateOrEnum itemOfDelegateOrEnum => itemOfDelegateOrEnum.Value,
				NamedTypeNotOfDelegateOrEnum namedType => CreateItemFromNamedTypeNotOfDelegateOrEnum(namedType.Value)
			};

		Item CreateItemFromNamedTypeNotOfDelegateOrEnum(
			INamedTypeSymbol namedType
		) {
			return new(
				DependsUpon:
					CreateDependsUpon(),
				Identifier:
					namedType.MetadataName,
				Items:
					CreateItems()
			);

			IReadOnlyCollection<DependUpon> CreateDependsUpon()	{
				return
					CreateDependsUponFromSymbolsOfReferrer(
						namedType
					)(
					 CreateSymbols()
					)
					.ToArray();

				IEnumerable<ISymbol> CreateSymbols() {
					return
						GetBasesOfTypeDeclaration(namedType)
						.Concat(CreateMemberSymbols());

					IEnumerable<ISymbol> CreateMemberSymbols() =>
						namedType
						.GetMembers()
						.SelectMany(GetNamedTypesReferencedByMember)
						.Where(
							referencedType =>
								SymbolEqualityComparer.Default.Equals(
									referencedType,
									namedType
								)
						);
				}
			}

			IReadOnlyList<Item> CreateItems() =>
				namedType
				.GetMembers()
				.Select(CreateItemWhenNamedType)
				.OfType<Item>()
				.ToArray();
		}

		IEnumerable<INamedTypeSymbol> GetNamedTypesReferencedByMember(
			ISymbol member
		) =>
			GetSymbolsReferencedByMember(getSymbolFromSyntaxNode, member)
			.Select(GetNamedTypeOfSymbol);
	}

	static INamedTypeSymbol GetNamedTypeOfSymbol(
		ISymbol symbol
	) =>
		symbol is INamedTypeSymbol namedType
		? namedType
		: symbol.ContainingType;
}
