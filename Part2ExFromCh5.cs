

using System.Text.RegularExpressions;
using static System.Console;
using LanguageExt;
using static LanguageExt.Prelude;

namespace MyFunc;

public class Part2ExFromCh5
{
	public static void Run()
	{
		WriteLine("Part 2 - Exercise from Chapter 6. From now on focusing on solving with LanguageExt instead of LaYumba.Functional");
		// Exercise1();
		// Exercise2();
		Exercise3MySolution();
		Exercise3HisSolution();
	}

	private static void Exercise1()
	{
		var result = EnumExt.Parse<DayOfWeek>("Friday");
		WriteLine(result);
		WriteLine(EnumExt.Parse<DayOfWeek>("Freeday"));
	}

	private static void Exercise2()
	{
		static bool isOdd(int i) => i % 2 == 1;
		WriteLine(new List<int>().LookupExt(isOdd));
		WriteLine(new List<int> { 1 }.LookupExt(isOdd));
		WriteLine(new List<int> { 2, 4, 5, 6 }.LookupExt(isOdd));
	}

	private static void Exercise3MySolution()
	{
		var email1 = EmailMySolution.Create("me@egill.rocks");
		var email2 = EmailMySolution.Create("me@egill");
		WriteLine(email1);
		WriteLine(email2);
		SomeEmailApi(email1.Match(
			e => e,
			() => throw new ArgumentException("Invalid email")
		));
	}

	private static void Exercise3HisSolution()
	{
		var email1 = EmailHisSolution.Create("coach@egill.com");
		var email2 = EmailHisSolution.Create("coach@egill");
		WriteLine(email1);
		WriteLine(email2);
		SomeEmailApi(email1.Match(
			e => e,
			() => throw new ArgumentException("Invalid email")
		));
	}

	private static void SomeEmailApi(string email)
	{
		// does something with email
		WriteLine($"Email sent to {email}");
	}

	public class EmailHisSolution
	{
		static readonly Regex regex = new(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");

		private string Value { get; }

		private EmailHisSolution(string value) => Value = value;

		public static Option<EmailHisSolution> Create(string s)
			 => regex.IsMatch(s)
					? Some(new EmailHisSolution(s))
					: None;

		public static implicit operator string(EmailHisSolution e)
			 => e.Value;
	}

	public readonly struct EmailMySolution
	{
		private string Value { get; }

		public static Option<EmailMySolution> Create(string email) => IsValid(email) ? Some(new EmailMySolution(email)) : None;

		private EmailMySolution(string value) => Value = value;

		private static bool IsValid(string email)
			=> email.Contains('@') && email.Contains('.') && !email.Contains(' ');

		public static implicit operator string(EmailMySolution email) => email.Value;
	}

	public static class EnumExt
	{
		public static Option<T> Parse<T>(string s) where T : struct, Enum
			=> Enum.TryParse(s, out T result) ? Some(result) : None;
	}

	public enum DayOfWeek
	{
		Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday
	}
}
