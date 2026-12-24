namespace DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._FormatDependsUponMapping;

using Xunit;

using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._FormatDependsUponMapping._;

public class Tests
{
	[Fact]
	public void IdentifierOfNullIsQuoted()
	{
		var actual =
			FormatDependsUponMapping(
				[new DependUpon(Identifier: "null", Items: [])]
			);

		Assert.Equal<IEnumerable<string>>(
			["dependsUpon: \"null\""],
			actual
		);
	}

	[Fact]
	public void IdentifierOfNullWithChildItemsIsQuoted()
	{
		var actual =
			FormatDependsUponMapping(
				[
					new DependUpon(
						Identifier: "parent",
						Items: [new DependUpon(Identifier: "null", Items: [])]
					)
				]
			);

		Assert.Equal<IEnumerable<string>>(
			[
				"dependsUpon:",
				"  id: parent",
				"  items: \"null\""
			],
			actual
		);
	}
}
