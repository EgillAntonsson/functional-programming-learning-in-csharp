using static System.Console;
using static System.Linq.Enumerable;
using static System.Math;
using MyFunc;

// Part2.Run();
// Part2UsingExt.Run();
// Part2ExFromCh6.Run();
Ch6Examples.Run();


// 1.1.1
var triple = (int x) => x * 3;
var range = Range(1, 3);
var triples = range.Select(triple);
// triples.ToList().ForEach(Console.WriteLine);

// 1.1.2
var isOdd = (int x) => x % 2 == 1;
int[] original = [7, 6, 1];
 
var sorted = original.OrderBy(x => x);
var filtered = original.Where(isOdd);
 
// original.ToList().ForEach(x => WriteLine($"Original: {x}"));
// sorted.ToList().ForEach(x => WriteLine($"Sorted: {x}"));
// filtered.ToList().ForEach(x => WriteLine($"Filtered: {x}"));


// 1.1.3
var nums = Range(-10000, 20001).Reverse().ToArray();
// => [10000, 9999, ... , -9999, -10000]

// non functional should fail i.e. not thread safe (but it doesn't fail in this case (only via Unity), which is interesting)).
var task1 = () => WriteLine(nums.Sum());
var task2 = () => { Array.Sort(nums); WriteLine(nums.Sum()); };
// Parallel.Invoke(task1, task2);
// should prints: 5004 (or another unpredictable value)
//         0

// 1.1.3 functional should be thread safe
var task3 = () => WriteLine(nums.OrderBy(x => x).Sum());
// Parallel.Invoke(task1, task3);
// prints: 0
//         0


// 1.2.2

var c = new Circle(24);
// WriteLine($"Circumference: {c.Circumference}");
// WriteLine($"Area: {c.Area}");


var (baseCcy, quoteCcy) = "EURUSD".SplitAt(3);
// WriteLine(baseCcy);  // => "EUR"
// WriteLine(quoteCcy); // => "USD"	

var pair = "EURUSD".CurrencyPair(3);
// WriteLine(pair.Base); // => (EUR, USD)
// WriteLine(pair.Quote); // => (EUR, USD)



var vatStart = VatStart(new UsAddress("ca"), new Order(new Product("book", 10m, false), 2));
// WriteLine($"VAT: {vatStart}"); // => VAT: 2.0
var japan = VatStart(new Address("jp"), new Order(new Product("sushi", 20m, true), 3));
// WriteLine($"VAT: {japan}"); // => VAT: 4.8

static decimal Vat(decimal rate, Order order)
   => order.NetPrice * rate;

static decimal VatStart(Address address, Order order)
   => address switch
   {
      UsAddress(var state) => Vat(RateByState(state), order),
      ("de") _ => DeVat(order),
      (var country) _ => Vat(RateByCountry(country), order),
   };
 
static decimal RateByState(string state)
   => state switch
   {
      "ca" => 0.1m,
      "ma" => 0.0625m,
      "ny" => 0.085m,
      _ => throw new ArgumentException($"Missing rate for {state}")
   };
 
static decimal DeVat(Order order)
   => order.NetPrice * (order.Product.IsFood ? 0.08m : 0.2m);
 
static decimal RateByCountry(string country)
   => country switch
   {
      "it" => 0.22m,
      "jp" => 0.08m,
      _ => throw new ArgumentException($"Missing rate for {country}")
   };

record Address(string Country);
record UsAddress(string State) : Address("us");


public record Circle(double Radius)
{
	public double Circumference
		=> PI * 2 * Radius;
 
	public double Area
	{
		get
		{
			var square = (double d) => Pow(d, 2);
			return PI * square(Radius);
		}
	}
}

public static class StringExtensions
{
	public static (string, string)
		SplitAt(this string s, int at)
		=> (s[..at], s[at..]);

	public static (string Base, string Quote)
		CurrencyPair(this string s, int at)
	{
		return (s[..at], s[at..]);
	}
}

readonly record struct Product(string Name, decimal Price, bool IsFood);

readonly record struct Order(Product Product, int Quantity)
{
	public decimal NetPrice => Product.Price * Quantity;
}

