namespace DevSnicket.Eunice._AnalyzeProject;

using static DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType._;
using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._;
using static DevSnicket.Eunice._AnalyzeProject._GetIdentifierOfAssembly;

using MemberBehavior = DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType.MemberBehavior;

static class _
{
	internal static async Task<AnalysisResult> AnalyzeProject(
		MemberBehavior memberBehavior,
		Project project
	) {
		var compilation =
			await project.GetCompilationAsync()
			?? throw new InvalidOperationException($"Project {project.Name} does not support compilation.");

		return new AnalysisResult(
			Errors:
				compilation
				.GetDiagnostics()
				.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
				.Select(diagnostic => diagnostic.ToString()),
			Yaml:
				FormatItemsAsYaml(CreateItemsInCompilation(memberBehavior, compilation))
		);
	}

	static IEnumerable<Item> CreateItemsInCompilation(
		MemberBehavior memberBehavior,
		Compilation compilation
	) {
		Dictionary<SyntaxTree, SemanticModel> semanticModelCache = [];

		return [
			new Item(
				DependsUpon: [],
				Identifier: GetIdentifierOfAssembly(compilation.Assembly),
				Items: CreateItemsFromMembersOfNamespace(compilation.GlobalNamespace)
			)
		];

		IReadOnlyList<Item> CreateItemsFromMembersOfNamespace(
			INamespaceSymbol @namespace
		) =>
			@namespace
			.GetMembers()
			.Select(CreateItemWhenNamespaceOrType)
			.OfType<Item>()
			.OrderBy(item => item.Identifier, StringComparer.Ordinal)
			.ToArray();

		Item? CreateItemWhenNamespaceOrType(
			ISymbol symbol
		) =>
			symbol is INamespaceSymbol @namespace
			? CreateItemFromNamespace(@namespace)
			: SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, compilation.Assembly)
				? CreateItemWhenNamedType(memberBehavior)(GetSymbolFromSyntaxNode)(symbol)
				: null;

		Item? CreateItemFromNamespace(
			INamespaceSymbol @namespace
		) =>
			CreateItemsFromMembersOfNamespace(@namespace) is { Count: > 0 } items
			? new Item(
				DependsUpon: [],
				Identifier: @namespace.Name,
				Items: items
			)
			: null;

		ISymbol? GetSymbolFromSyntaxNode(
			SyntaxNode syntaxNode
		) =>
			GetSemanticModelOfSyntaxTree(syntaxNode.SyntaxTree)
			.GetSymbolInfo(syntaxNode)
			.Symbol;

		SemanticModel GetSemanticModelOfSyntaxTree(
			SyntaxTree syntaxTree
		) {
			if (!semanticModelCache.TryGetValue(syntaxTree, out var semanticModel))
			{
				semanticModel = compilation.GetSemanticModel(syntaxTree);

				semanticModelCache.Add(syntaxTree, semanticModel);
			}

			return semanticModel;
		}
	}
}
