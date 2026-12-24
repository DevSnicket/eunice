namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;

using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateDependsUponFromSymbolsOfReferrer._;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateItemWhenDelegateOrEnumOrGetNamedType;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._FormatIdentifierOfSymbol;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._GetBasesOfTypeDeclaration;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._GetImplementationOfMember;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._GetSymbolsReferencedByMember._;

static class _CreateItemWithMembers
{
	internal static Func<ISymbol, Item?> CreateItemWithMembers(
		Func<SyntaxNode, ISymbol?> getSymbolFromSyntaxNode
	) {
		return CreateItemWhenNamedType;

		Item? CreateItemWhenNamedType(
			ISymbol symbol
		) =>
			CreateItemWhenDelegateOrEnumOrGetNamedType(symbol) switch {
				null =>
					null,
				ItemOfDelegateOrEnum itemOfDelegateOrEnum =>
					itemOfDelegateOrEnum.Value,
				NamedTypeNotOfDelegateOrEnum namedType =>
					CreateItemFromNamedTypeNotOfDelegateOrEnum(namedType.Value)
			};

		Item CreateItemFromNamedTypeNotOfDelegateOrEnum(
			INamedTypeSymbol namedType
		) {
			return new(
				DependsUpon:
					CreateDependsUponFromSymbolsOfReferrer(namedType)(
						GetBasesOfTypeDeclaration(namedType)
					)
					.ToArray(),
				Identifier:
					namedType.MetadataName,
				Items:
					CreateItems()
			);

			IReadOnlyList<Item> CreateItems() =>
				namedType
				.GetMembers()
				.Select(CreateItemFromMemberOrNestedType)
				.OfType<Item>()
				.ToArray();
		}

		Item? CreateItemFromMemberOrNestedType(
			ISymbol memberOrNestedType
		) {
			return
				CreateItemWhenNamedType(memberOrNestedType)
				?? FromMember();

			Item? FromMember() =>
				GetImplementationOfMember(memberOrNestedType) is { } implementation
				? CreateItemFromMemberImplementation(implementation)
				: null;
		}

		Item CreateItemFromMemberImplementation(
			ISymbol member
		) =>
			new(
				DependsUpon:
					CreateDependsUponFromSymbolsOfReferrer(member)(
						GetSymbolsReferencedByMember(getSymbolFromSyntaxNode, member)
					)
					.ToArray(),
				Identifier:
					FormatIdentifierOfSymbol(member),
				Items:
					[]
			);
	}
}
