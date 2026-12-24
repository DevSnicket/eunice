// Copyright (c) 2020 Graham Dyson. All Rights Reserved. Unauthorized copying of this file, via any medium is strictly prohibited. Proprietary and confidential.
namespace DevSnicket.Eunice._AnalyzeProject._CreateItemWhenNamedType;

using static DevSnicket.Eunice._AnalyzeProject._GetIdentifierOfAssembly;

static class _FormatIdentifierOfSymbol
{
	internal static string FormatIdentifierOfSymbol(
		ISymbol symbol)
	{
		return
			symbol switch
			{
				IAssemblySymbol assembly => GetIdentifierOfAssembly(assembly),
				_ =>
					symbol.MetadataName
					+ (
						symbol switch
						{
							IMethodSymbol method => FormatIdentifierSuffixOfMethod(method),
							_ => ""
						}
					)
			};
	}

	static string FormatIdentifierSuffixOfMethod(
		IMethodSymbol method)
	{
		return
			method.ContainingType.GetMembers().Any(IsOverload)
			? FormatParameters(method.Parameters)
			: "";

		bool IsOverload(
			ISymbol member)
		{
			return
				member is IMethodSymbol siblingMethod
				&& siblingMethod != method
				&& siblingMethod.MetadataName == method.MetadataName;
		}
	}

	static string FormatParameters(
		IReadOnlyCollection<IParameterSymbol> parameters)
	{
		return
			parameters.Count == 0
			? ""
			: $"({FormatParameterItems()})";

		string FormatParameterItems()
		{
			return string.Join(",", parameters.Select(FormatTypeOfParameter));
		}
	}

	static string FormatTypeOfParameter(
		IParameterSymbol parameter)
	{
		return FormatType(parameter.Type);
	}

	static string FormatType(
		ITypeSymbol type)
	{
		return
			type switch
			{
				IArrayTypeSymbol array => $"{FormatType(array.ElementType)}[]",
				_ => GetQualifiedName(type)
			};
	}

	static string GetQualifiedName(
		ISymbol symbol)
	{
		var qualifiedNameOfContainingSymbol =
			string.IsNullOrEmpty(symbol.MetadataName)
			? symbol.ContainingAssembly.Name
			: GetQualifiedName(symbol);

		return $"{qualifiedNameOfContainingSymbol}.{symbol.MetadataName}";
	}
}