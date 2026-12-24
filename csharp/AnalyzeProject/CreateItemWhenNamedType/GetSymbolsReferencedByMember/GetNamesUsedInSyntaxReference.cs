namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._GetSymbolsReferencedByMember;

static class _GetNamesUsedInSyntaxReference {
	internal static IEnumerable<SyntaxNode> GetNamesUsedInSyntaxReference(
		SyntaxReference syntaxReference
	) =>
		syntaxReference
		.GetSyntax()
		.DescendantNodes(syntaxNode => !AreChildrenIgnored(syntaxNode))
		.Where(IsName);

	static bool AreChildrenIgnored(
		SyntaxNode syntaxNode
	) =>
		syntaxNode is MemberAccessExpressionSyntax or QualifiedNameSyntax;

	static bool IsName(
		SyntaxNode syntaxNode
	) =>
		syntaxNode is IdentifierNameSyntax or MemberAccessExpressionSyntax or QualifiedNameSyntax;
}
