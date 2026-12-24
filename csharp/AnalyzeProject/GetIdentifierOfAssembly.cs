namespace DevSnicket.Eunice._AnalyzeProject;

static class _GetIdentifierOfAssembly {
	internal static string GetIdentifierOfAssembly(
		IAssemblySymbol assembly
	) =>
		assembly.Modules.First().Name;
}