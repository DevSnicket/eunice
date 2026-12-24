// Copyright (c) 2020 Graham Dyson. All Rights Reserved. Unauthorized copying of this file, via any medium is strictly prohibited. Proprietary and confidential.
namespace DevSnicket.Eunice._AnalyzeProject;

static class _GetIdentifierOfAssembly
{
	internal static string GetIdentifierOfAssembly(
		IAssemblySymbol assembly)
	{
		return assembly.Modules.First().Name;
	}
}