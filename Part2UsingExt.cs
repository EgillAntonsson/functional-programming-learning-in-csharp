using static System.Console;
using LanguageExt;
using static LanguageExt.Prelude;

namespace MyFunc;

public static class DictExtUsingExt
{
	public static Option<T> LookupExt<K, T>(this IDictionary<K, T> dict, K key)
		=> dict.TryGetValue(key, out T? value) ? Some(value) : None;

	public static Option<T> LookupExt<T>(this IEnumerable<T> items, Func<T, bool> predicate)
		=> items.Where(predicate).ToOption();
}

public class Part2UsingExt
{
	public static void Run()
	{
		// var opt = Some(12366);
		// WriteLine(opt.Match
		// (
		// 	Some: v => $"Value = {v}",
		// 	None: () => "None")
		// );

		// PartialToTotalWithOption();
		AgeTypeExample();
	}

	private static void PartialToTotalWithOption()
	{
		
		var result = parseInt("127");
		WriteLine(result);
		WriteLine(parseInt("abc"));
		
		var dict = new Dictionary<string, string>
		{
			{ "red", "rojo" }
		};
		
		WriteLine(dict.LookupExt("red"));
		WriteLine(dict.LookupExt("blue"));
	}

	private static void AgeTypeExample()
	{
		static Risk CalculateRiskProfile(AgeExt age) => (age < 60) ? Risk.Low : Risk.Medium;
		
		Risk risk_withSmart = AgeExt.Create(43).Match( // this is the None case
			CalculateRiskProfile,
			() => throw new ArgumentException("Invalid age")
		);
		WriteLine(risk_withSmart);
	}

}

public readonly struct AgeExt
{
	public int Value { get; }

	public static Option<AgeExt> Create(int age) => IsValid(age) ? Some(new AgeExt(age)) : None;

	private AgeExt(int value) => Value = value;

	public override string ToString() => Value.ToString();

	private static bool IsValid(int age) => 0 <= age && age < 120;

	public static bool operator <(AgeExt l, AgeExt r) => l.Value < r.Value;
	public static bool operator >(AgeExt l, AgeExt r) => l.Value > r.Value;

	public static bool operator <(AgeExt l, int r) => l < new AgeExt(r);
	public static bool operator >(AgeExt l, int r) => l > new AgeExt(r);
}
