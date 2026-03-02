
using static System.Console;
// using static System.Linq.Enumerable;

using LaYumba.Functional;
// using static LanguageExt.Prelude;
using LanguageExt;
using Pet = System.String;
using System.Runtime.CompilerServices;


namespace MyFunc;

public class Ch6Examples
{
	public static void Run()
	{
		WriteLine("Examples from Chapter 6. Focusing on solving LanguageExt (but also LaYumba)");
		// MapOnCollectionFunctor();
		// MapOnOptionFunctor();
		// AgeWithMap();
		// BindOnOptionFunctor();
		// SimpleProgramWithBind();
		// BindOnCollectionFunctor();
		// WhereFilter();
		OptionAsEnumerable();

		WriteLine("I'm done with the examples, and next up is to do the exercises from Chapter 6, likely in agit separate class and file.");
	}

static IEnumerable<SubjectYumb> Population =>
[
	 new SubjectYumb(Age.Create(33), Gender.Male),
   new SubjectYumb(F.None, Gender.Female),
   new SubjectYumb(Age.Create(37), Gender.Female)
];

static Seq<SubjectExt> PopulationExt =>
[
	 new SubjectExt(AgeExt.Create(33), Gender.Male),
   new SubjectExt(Prelude.None, Gender.Female),
   new SubjectExt(AgeExt.Create(37), Gender.Female)
];

	private static void OptionAsEnumerable()
	{
		IEnumerable<LaYumba.Functional.Option<Age>> optionalAges = Population.Map(p => p.Age);
// => [Some(Age(33)), None, Some(Age(37))]
		optionalAges.ForEach(optAge => optAge.ForEach(age => WriteLine(age)));
		// => 33
		// => 37

		// the Bind overload is used to flatten the collection of options into a collection of values.
		IEnumerable<Age> statedAges = Population.Bind(p => p.Age);
		statedAges.ForEach(age => WriteLine(age));

		var averageAge = statedAges.Map(age => age.Value).Average();
		WriteLine($"Average age is {averageAge}");

		// LanguageExt's Option<T> doesn't directly satisfy IEnumerable<T>, so you need .AsEnumerable() or .ToSeq().
		// But .AsEnumerable() returns IEnumerable<T>, which makes both LaYumba's and LanguageExt's Bind extension methods on IEnumerable<T> equally valid — hence the ambiguity.
		// Using .ToSeq() returns a Seq<AgeExt>, which matches Seq<T>.Bind(Func<T, Seq<R>>) specifically, avoiding the ambiguity.
		IEnumerable<AgeExt> statedAgesExt = PopulationExt.Bind(p => p.Age.ToSeq());
		statedAgesExt.ForEach(age => WriteLine(age));

		var averageAgeExt = statedAgesExt.Map(age => age.Value).Average();
		WriteLine($"Average age is {averageAgeExt}");
	}

	private static void WhereFilter()
	{

		bool IsNatural(int i) => i >= 0;
		// LaYumba
		LaYumba.Functional.Option<int> ToNatural(string s) => Int.Parse(s).Where(IsNatural);

		ToNatural("2").ForEach(WriteLine);		// 2
		ToNatural("-2").ForEach(WriteLine);    // => Nothing written
		ToNatural("hello").ForEach(WriteLine); // => Nothhing written

		// LanguageExt, has both Where and Filter that seem to do the exactly the same.
		LanguageExt.Option<int> ToNaturalExt(string s) => Prelude.parseInt(s).Filter(IsNatural);

		WriteLine("LanguageExt:");
		WriteLine(ToNaturalExt("2").Where(IsNatural));     // => Some(2)
		WriteLine(ToNaturalExt("-2").Where(IsNatural));    // => None
		WriteLine(ToNaturalExt("hello").Where(IsNatural)); // => None

		ToNaturalExt("2").Where(IsNatural).IfSome(WriteLine);   // => 2
		ToNaturalExt("-2").Where(IsNatural).IfSome(WriteLine);  // => Nothing is written
		ToNaturalExt("hello").Where(IsNatural).IfSome(WriteLine); // => Nothing is written

		ToNaturalExt("2").IfNone(() => -500).Pipe(WriteLine);     // => 2
		ToNaturalExt("-2").IfNone(() => -500).Pipe(WriteLine);    // => -500
		ToNaturalExt("hello").IfNone(() => -500).Pipe(WriteLine); // => -500
	}

	public record Neighbor(string Name, IEnumerable<Pet> Pets);

	private static void BindOnCollectionFunctor()
	{
		// Without lib and without bind.
		var seq = new Seq<int> { 1, 2, 3 };
		var resWithout = seq.Select(i => new Seq<int> { i, i * 10 });
		resWithout.ToList().ForEach(x => WriteLine($"[{string.Join(", ", x)}]")); // => [[1, 10], [2, 20], [3, 30]]

		// without lib but with bind
		var resWithSelectMany = seq.SelectMany(i => new Seq<int> { i, i * 10 });
		resWithSelectMany.ToList().ForEach(WriteLine); // => [1, 10, 2, 20, 3, 30]

		var neighbors = new Neighbor[]
		{
	 new (Name: "John", Pets: ["Fluffy", "Thor"]),
	 new (Name: "Tim",  Pets: []),
	 new (Name: "Carl", Pets: ["Sybil"]),
		};

		// With LaYumba
		IEnumerable<IEnumerable<Pet>> nested = neighbors.Map(n => n.Pets);
		// => [["Fluffy", "Thor"], [], ["Sybil"]]
		nested.ForEach(x => WriteLine($"[{string.Join(", ", x)}]"));

		// have to use this syntax to avoid ambiguity with LanguageExt (and others...)
		IEnumerable<Pet> flat = EnumerableExt.Bind(neighbors, n => n.Pets);
		flat.ToList().ForEach(WriteLine);
		// => ["Fluffy", "Thor", "Sybil"]

		// LaYumba Monadic Return
		var empty = F.List<string>();
		var single = F.List("only one");
		var many = F.List("many", "items", "in", "this", "list");

		// With LanguageExt
		var neighborsExt = new Seq<Neighbor>(
		[
	 new (Name: "John", Pets: ["Fluffy", "Thor"]),
	 new (Name: "Tim",  Pets: []),
	 new (Name: "Carl", Pets: ["Sybil"]),
		]);

		var nestedExt = Prelude.map(n => n.Pets, neighborsExt);
		nestedExt.ForEach(x => WriteLine($"[{string.Join(", ", x)}]"));

		var nestedExt2 = new Seq<Neighbor>(neighbors).Map(n => n.Pets);
		nestedExt2.ForEach(x => WriteLine($"[{string.Join(", ", x)}]"));

		var flatExt = neighborsExt.Bind(n => new Seq<Pet>(n.Pets));
		flatExt.ForEach(WriteLine);

		var flatExt2 = new Seq<Neighbor>(neighbors).Bind(n => new Seq<Pet>(n.Pets));
		flatExt2.ForEach(WriteLine);
	}

	private static void SimpleProgramWithBind()
	{
		WriteLine($"Only {ReadAge()}! That's young!");

		static Age ReadAge()
			 => ParseAge(Prompt("Please enter your age")).Match
			 (() => ReadAge(), (age) => age);

		static LaYumba.Functional.Option<Age> ParseAge(string s)
			 => Int.Parse(s).Bind(Age.Create);

		static string Prompt(string msg)
		{
			WriteLine(msg);
			return ReadLine();
		}

	}

	private static void BindOnOptionFunctor()
	{
		// without bind
		LaYumba.Functional.Option<int> optI = F.Some(3);
		var nestedOpt = optI.Map(i => Age.Create(42));
		WriteLine(nestedOpt); // => Some(Some(42))

		Func<string, LaYumba.Functional.Option<Age>> parseAge = s
	 => Int.Parse(s).Bind(Age.Create);

		WriteLine(parseAge("26"));        // => Some(26)
		WriteLine(parseAge("notAnAge"));  // => None
		WriteLine(parseAge("180"));       // => None


		LanguageExt.Option<int> optIExt = Prelude.Some(3);
		var nestedOptExt = optIExt.Map(i => AgeExt.Create(42));
		WriteLine(nestedOptExt); // => Some(Some(42))

		Func<string, LanguageExt.Option<AgeExt>> parseAgeExt = s
	 => Prelude.parseInt(s).Bind(AgeExt.Create);

		WriteLine(parseAgeExt("26"));        // => Some(26)
		WriteLine(parseAgeExt("notAnAge"));  // => None
		WriteLine(parseAgeExt("180"));       // => None	
	}

	private static void MapOnOptionFunctor()
	{
		var greet = (string name) => $"hello, {name}";

		LaYumba.Functional.Option<string> empty = F.None;
		LaYumba.Functional.Option<string> optJohn = F.Some("John");

		WriteLine(empty.Map(greet));   // => None
		WriteLine(optJohn.Map(greet)); // => Some("hello, John")
		empty.Map(greet).ForEach(WriteLine); // => nothing is printed
		optJohn.Map(greet).ForEach(WriteLine);// => "hello, John"

		LanguageExt.Option<string> emptyExt = Prelude.None;
		LanguageExt.Option<string> optJohnExt = Prelude.Some("John");
		WriteLine(emptyExt.Map(greet));
		WriteLine(optJohnExt.Map(greet));

		string msgIfNone = "This is executed if None";
		optJohnExt.Map(greet).IfNone(() => msgIfNone).Pipe(WriteLine);
		emptyExt.Map(greet).IfNone(() => msgIfNone).Pipe(WriteLine);

		WriteLine(Prelude.map(greet, optJohnExt));
		Prelude.map(greet, emptyExt).IfNone(() => msgIfNone).Pipe(WriteLine);

	}

	private static void MapOnCollectionFunctor()
	{
		var triple = (int x) => 3 * x;

		var resWithout = Enumerable.Range(1, 3).Select(triple);
		resWithout.ToList().ForEach(WriteLine); // => 3, 6, 9

		// LaYumba
		Enumerable.Range(1, 3).Map(triple).ForEach(WriteLine); // => 3, 6, 9

		// with LaunguageExt
		var lstExt = new Lst<int>().AddRange(Enumerable.Range(1, 3));
		lstExt.Map(triple).ForEach(WriteLine); // => 3, 6, 9
		Prelude.map(triple, lstExt).ForEach(WriteLine); // => 3, 6, 9

		Prelude.map(triple, Prelude.Seq(Enumerable.Range(1, 15))).ForEach(WriteLine); // => 3, 6, 9
	}

	private static void AgeWithMap()
	{
		static Risk CalculateRiskProfileLaYumb(Age age) => (age < 60) ? Risk.Low : Risk.Medium;

		static LaYumba.Functional.Option<Risk> RiskOfLaYumba(SubjectYumb subject)
	 => subject.Age.Map(CalculateRiskProfileLaYumb);

		WriteLine(RiskOfLaYumba(new SubjectYumb(Age.Create(43), Gender.Male)));
		WriteLine(RiskOfLaYumba(new SubjectYumb(Age.Create(678), Gender.Male)));


		static Risk CalculateRiskProfileExt(AgeExt age) => (age < 60) ? Risk.Low : Risk.Medium;

		static LanguageExt.Option<Risk> RiskOfExt(SubjectExt subject)
	 => subject.Age.Map(CalculateRiskProfileExt);

		WriteLine(RiskOfExt(new SubjectExt(AgeExt.Create(43), Gender.Female)));
		WriteLine(RiskOfExt(new SubjectExt(AgeExt.Create(678), Gender.Female)));
	}

	record SubjectExt
	(
		LanguageExt.Option<AgeExt> Age,
		LanguageExt.Option<Gender> Gender
	);

	record SubjectYumb
(
	 LaYumba.Functional.Option<Age> Age,
	 LaYumba.Functional.Option<Gender> Gender
// many more fields...
);

	public enum Gender
	{
		Male, Female
	}
}