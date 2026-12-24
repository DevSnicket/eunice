namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;

using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateItemWithMembers;
using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._CreateItemWithoutMembers;

static class _
{
	internal static Func<Func<SyntaxNode, ISymbol?>, Func<ISymbol, Item?>> CreateItemWhenNamedType(
		MemberBehavior memberBehavior
	) =>
		memberBehavior switch {
			None =>
				CreateItemWithoutMembers,
			Level =>
				CreateItemWithMembers
		};
}
