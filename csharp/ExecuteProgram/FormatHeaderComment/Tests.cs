namespace DevSnicket.Eunice._ExecuteProgram._FormatHeaderComment;

using Xunit;
using static DevSnicket.Eunice._ExecuteProgram._FormatHeaderComment._;

public class Tests
{
	[Fact]
	public void Formats() =>
		Assert.Equal(
			"# created by Eunice for C# (https://devsnicket.com/eunice) version 1.2.3 on 0001-02-03T04:05:06.007Z",
			FormatHeaderComment(
				new DateTime(1, 2, 3, 4, 5, 6, 7, DateTimeKind.Utc),
				new Version(1, 2, 3)
			)
		);
}
