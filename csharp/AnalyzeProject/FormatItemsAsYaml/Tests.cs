namespace DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml;

using Xunit;

using static DevSnicket.Eunice._AnalyzeProject._FormatItemsAsYaml._;

public class Tests
{
	[Fact]
	public void IdentifierOfNullIsQuotedInEmptyItem()
	{
		var actual =
			FormatItemsAsYaml(
				[
					new Item(
						DependsUpon: [],
						Identifier: "null",
						Items: []
					)
				]
			);

		Assert.Equal<IEnumerable<string>>(
			["- \"null\""],
			actual
		);
	}

	[Fact]
	public void IdentifierOfNullIsQuotedInItemWithChildItems()
	{
		var actual =
			FormatItemsAsYaml(
				[
					new Item(
						DependsUpon: [],
						Identifier: "null",
						Items: [
							new Item(
								DependsUpon: [],
								Identifier: "child",
								Items: []
							)
						]
					)
				]
			);

		Assert.Equal<IEnumerable<string>>(
			[
				"- id: \"null\"",
				"  items: child"
			],
			actual
		);
	}
}
