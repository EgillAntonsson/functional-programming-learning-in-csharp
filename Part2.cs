using LaYumba.Functional;
using static LaYumba.Functional.F;
using Unit = System.ValueTuple;
using static System.Console;

namespace MyFunc;

public static class Instrumentation
{
	public static void Time<Unit>(string op, Action act) => Time(op, act.ToFunc());

	public static T Time<T>(string op, Func<T> f)
	{
		// var sw = new Stopwatch();
		// sw.Start();

		T t = f();

		// sw.Stop();
		// WriteLine($"{op} took {sw.ElapsedMilliseconds}ms");
		return t;
	}
}

public class Age_notSmart
{
	private int Value { get; }

	public Age_notSmart(int value)
	{
		if (!IsValid(value))
			throw new ArgumentException($"{value} is not a valid age");

		Value = value;
	}

	private static bool IsValid(int age)
		=> 0 <= age && age < 120;

	public static bool operator <(Age_notSmart l, Age_notSmart r) => l.Value < r.Value;
	public static bool operator >(Age_notSmart l, Age_notSmart r) => l.Value > r.Value;

	public static bool operator <(Age_notSmart l, int r) => l < new Age_notSmart(r);
	public static bool operator >(Age_notSmart l, int r) => l > new Age_notSmart(r);
}

public readonly struct Age
{
	public int Value { get; }

	public static Option<Age> Create(int age) => IsValid(age) ? Some(new Age(age)) : None;

	private Age(int value) => Value = value;

	private static bool IsValid(int age) => 0 <= age && age < 120;

	public override string ToString() => Value.ToString();

	public static bool operator <(Age l, Age r) => l.Value < r.Value;
	public static bool operator >(Age l, Age r) => l.Value > r.Value;

	public static bool operator <(Age l, int r) => l < new Age(r);
	public static bool operator >(Age l, int r) => l > new Age(r);
}


enum Risk { Low, Medium, High }

public class Part2
{
	public static void Run()
	{
		// AgeTypeExample();
		// Ch4UsingToFunc();
		// Ch5OptionsBasics();
		// MatchOption();
		// PartialToTotalWithOption();
	}

	private static void PartialToTotalWithOption()
	{
		var result = Int.Parse("127");
		WriteLine(result);
		WriteLine(Int.Parse("abc"));

		var dict = new Dictionary<string, string>
		{
			{ "red", "rojo" }
		};
		WriteLine(dict.Lookup("red"));
		WriteLine(dict.Lookup("blue"));
	}

	private static void MatchOption()
	{
		Option<int> opt = 123;
		var result = opt.Match(
			static () => "No value",
			static (i) => $"The value is {i}"
		);
		WriteLine(result);

		static string Greet(Option<string> greetee) => greetee.Match(
			static () => "Sorry, who?",
			static (name) => $"Hello, {name}"
		);

		WriteLine(Greet("John")); // => "Hello, John"
		WriteLine(Greet(None)); // => "Sorry, who?"

		// Below demonstrates that a function that returns null will be converted to None.
		// var empty = new NameValueCollection();
		// Option<string> green = empty["green"];
		// WriteLine(green);
	}

	private static void Ch5OptionsBasics()
	{
		static Option<int> ParseInt(string s)
			=> int.TryParse(s, out var i) ? Some(i) : None;

		var result = ParseInt("123");
		WriteLine(result);
		WriteLine(ParseInt("abc"));

		Option<string> _ = None;
		Option<string> egill = Some("Egill");
		WriteLine(_);
		WriteLine(egill);
	}

	private static void Ch4UsingToFunc()
	{
		var result = Instrumentation.Time("Multiply by 3", () => 3 * 3);
		WriteLine(result);

		Action theAct = () => WriteLine("doing the action");
		Instrumentation.Time<Unit>("action", theAct);
	}

	private static void AgeTypeExample()
	{
		// Age -> Risk
		static Risk CalculateRiskProfile_notSmart(Age_notSmart age) => (age < 60) ? Risk.Low : Risk.Medium;

		var risk = CalculateRiskProfile_notSmart(new Age_notSmart(43));
		WriteLine(risk);


		static Risk CalculateRiskProfile(Age age) => (age < 60) ? Risk.Low : Risk.Medium;

		Risk risk_withSmart = Age.Create(43).Match(
			static () => throw new ArgumentException("Invalid age"), // this is the None case
			static (age) => CalculateRiskProfile(age)
		);
		WriteLine(risk_withSmart);
	}


}