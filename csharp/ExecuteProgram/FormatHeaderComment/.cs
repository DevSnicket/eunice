namespace DevSnicket.Eunice._ExecuteProgram._FormatHeaderComment;

static class _
{
	internal static string FormatHeaderComment(
		DateTime dateTime,
		Version version
	) =>
		string.Join(
			" ",
			[
				"# created by Eunice for C# (https://devsnicket.com/eunice) version",
				version.ToString(3),
				"on",
				dateTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ") // cspell:disable-line
			]
		);
}
