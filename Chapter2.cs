
using System.Data;
using static System.Console;
using static System.Linq.Enumerable;

namespace MyFunc;
public static class Extensions
{
	public static IEnumerable<T> MyWhere<T>
	(this IEnumerable<T> ts, Func<T, bool> predicate)
	{
		foreach (T t in ts)
			if (predicate(t))
				yield return t;
	}

	public static Func<T2, T1, R> SwapArgs<T1, T2, R>(this Func<T1, T2, R> f) => (t2, t1) => f(t1, t2);

	// Ex. 2.2
	public static Func<T, bool> Nay<T>(this Func<T, bool> predicate) => t => !predicate(t);

	// Ex 2.3
	public static IEnumerable<T> MyQuickSort<T>(this IEnumerable<T> ts) where T : IComparable<T>
	{
		if (!ts.Any())
			return Empty<T>();

		// my solution.
		var pivot = ts.First();
		var lessThanPivot = ts.Skip(1).Where(t => t.CompareTo(pivot) < 0).MyQuickSort();
		var greaterThanPivot = ts.Skip(1).Where(t => t.CompareTo(pivot) >= 0).MyQuickSort();

		return lessThanPivot.Concat([pivot]).Concat(greaterThanPivot);

		// The book's solution.
	// 	 var pivot = ts.First();
	//     var rest = ts.Skip(1);

	//      var small = from item in rest where item.CompareTo(pivot) < 0 select item;
	//      var large = from item in rest where item.CompareTo(pivot) >= 0 select item;

	//      return small.ToList().MyQuickSort()
	//         .Append(pivot)
	//         .Concat(large.ToList().MyQuickSort());
	}
}

static class StringExt
{
	public static string ToSentenceCase(this string s)
			=> s == string.Empty
				? string.Empty
				: char.ToUpperInvariant(s[0]) + s.ToLower()[1..];
}

public static class ListFormatter
{
public static List<string> Format(List<string> list)
=> list.AsParallel()
	.Select(StringExt.ToSentenceCase)
	.Zip(Range(1, list.Count).AsParallel(), (s, i) => $"{i}. {s}")
	.ToList();
}

public abstract record Command(DateTime Timestamp);

public record MakeTransfer
(
	Guid DebitedAccountId,

	string Beneficiary,
	string Iban,
	string Bic,

	DateTime Date,
	decimal Amount,
	string Reference,
	DateTime Timestamp = default
)
	: Command(Timestamp)
{
	public static MakeTransfer Dummy
		=> new(default, string.Empty, string.Empty
				, string.Empty, default, default, string.Empty);
}


public interface IValidator<T>
{
	bool IsValid(T item);
}

public delegate DateTime Clock();

public record DateNotPastValidator(Clock Clock)
	: IValidator<MakeTransfer>
{
	public bool IsValid(MakeTransfer transfer)
			=> Clock().Date <= transfer.Date.Date;
}

public class Part1Chapter2And3
{
	public static void Run()
	{
		// DelegateExample();
		// Range(1, 10).MyWhere(x => x % 2 == 0).ToList().ForEach(x => WriteLine(x));
		// AdapterExample();
		// FuncFactoryExample();
		// Ch2Exercise2();
		// Ch2Exercise3();
		// Ch3ZipToKeepPure();
		// Ch3SeparateLogicFromIo();
		Ch3NowDateViaFunc();
	}

	private static void Ch3NowDateViaFunc()
	{
		// for unit testing
		DateTime fixedDate = new(2021, 3, 12);

		var dto = MakeTransfer.Dummy with { Date = fixedDate };
		var isValid = new DateNotPastValidator(() => fixedDate).IsValid(dto);
		WriteLine(isValid);

		// for the real application
		var realDto = MakeTransfer.Dummy with { Date = fixedDate };
		var realIsValid = new DateNotPastValidator(() => DateTime.UtcNow).IsValid(realDto);
		WriteLine(realIsValid);
	}

	private static void Ch3SeparateLogicFromIo()
	{
		string enterName = "Enter your name:";
		Func<string, string> greet = name => $"Hello {name}";

		WriteLine(enterName);
		var readline = ReadLine();
		var name = readline ?? "stranger";
		WriteLine(greet(name));
	}

	private static void Ch3ZipToKeepPure()
	{
		List<string> list = ["BanaNA", "apple", "TWIG"];
		var formattedList = ListFormatter.Format(list);
		formattedList.ForEach(WriteLine);
	}

	private static void Ch2Exercise2()
	{
		Func<bool> negate(Func<bool> f) => () => !f();

		var isFalse = negate(() => true);
		WriteLine(isFalse()); // => false
		var isTrue = negate(() => false);
		WriteLine(isTrue()); // => true

		Func<int, bool> isEven = i => i % 2 == 0;
		var yes =  isEven.Nay();
		WriteLine(yes(2)); // => false
		WriteLine(yes(3)); // => true
	}

	private static void Ch2Exercise3()
	{
		List<int> list = new() { 5, 3, 8, 1, 2 };
		var sortedList = list.MyQuickSort();
		WriteLine(string.Join(", ", sortedList)); // => [1, 2, 3, 5, 8]

	}

	private static void FuncFactoryExample()
	{
		Func<int, bool> isMod(int n) => i => i % n == 0;

		WriteLine(string.Join(", ", Range(1, 20).Where(isMod(2)))); // => [2, 4, 6, 8, 10, 12, 14, 16, 18, 20]
		WriteLine(string.Join(", ", Range(1, 20).Where(isMod(3)))); // => [3, 6, 9, 12, 15, 18]
	}

	private static void AdapterExample()
	{
		var divide = (int x, int y) => x / y;
		WriteLine(divide(10, 2));

		var divideBy = divide.SwapArgs();
		WriteLine(divideBy(2, 10));
	}

	private static void DelegateExample()
	{
		// delegate
		var list = Range(1, 10).Select(i => i * 3).ToList();
		
		Comparison<int> alphabetically = (l, r)
			=> l.ToString().CompareTo(r.ToString());
		
		list.Sort(alphabetically);
		WriteLine(string.Join(", ", list));

		// lambda
		var listLambda = Range(1, 10).Select(i => i * 3).ToList();
		listLambda.Sort((l, r) => l.ToString().CompareTo(r.ToString()));
		listLambda.ForEach(i => WriteLine(i));

		// lamda with closures.
		var days = Enum.GetValues(typeof(DayOfWeek)).Cast<DayOfWeek>();
		// => [Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday]
		
		IEnumerable<DayOfWeek> daysStartingWith(string s) => days.Where(d => d.ToString().StartsWith(s));

		WriteLine(string.Join(", ", daysStartingWith("S"))); // => [Sunday, Saturday]
	}
}