namespace DevSnicket.Eunice._ExecuteProgram._WriteNameAndVersion;

using Xunit;

using static DevSnicket.Eunice._ExecuteProgram._WriteNameAndVersion._;

public class Tests
{
	record ResetColor : SideEffect;
	record SetForegroundColor(ConsoleColor Color) : SideEffect;
	record Write(string Text) : SideEffect;
	record WriteLine(string Text) : SideEffect;

	abstract record SideEffect;

	[Fact]
	public void WritesEuniceWithColorAndThreePartVersion()
	{
		List<SideEffect> actualSideEffects = [];

		WriteNameAndVersion(
			new Parameter(
				ResetColor: () => actualSideEffects.Add(new ResetColor()),
				SetForegroundColor: color => actualSideEffects.Add(new SetForegroundColor(color)),
				Version: new Version(1, 2, 3, 4),
				Write: text => actualSideEffects.Add(new Write(text)),
				WriteLine: text => actualSideEffects.Add(new WriteLine(text))
			)
		);

		Assert.Equal<SideEffect>(
			[
				new SetForegroundColor(ConsoleColor.Red),
				new Write("e"),
				new SetForegroundColor(ConsoleColor.Green),
				new Write("uni"),
				new SetForegroundColor(ConsoleColor.Red),
				new Write("ce"),
				new ResetColor(),
				new WriteLine(" for C# 1.2.3"),
				new WriteLine("")
			],
			actualSideEffects
		);
	}
}
