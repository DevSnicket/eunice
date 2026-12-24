namespace DevSnicket.Eunice._ExecuteProgram._WriteNameAndVersion;

record Parameter(
	Action ResetColor,
	Action<ConsoleColor> SetForegroundColor,
	Version Version,
	Action<string> Write,
	Action<string> WriteLine
);

static class _
{
	internal static void WriteNameAndVersion(
		Parameter parameter
	) {
		parameter.SetForegroundColor(ConsoleColor.Red);
		parameter.Write("e");
		parameter.SetForegroundColor(ConsoleColor.Green);
		parameter.Write("uni");
		parameter.SetForegroundColor(ConsoleColor.Red);
		parameter.Write("ce");
		parameter.ResetColor();
		parameter.WriteLine(" for C# " + parameter.Version.ToString(3));
		parameter.WriteLine("");
	}
}
