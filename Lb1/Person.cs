using System;

namespace Lb1
{
	/// <summary>
	/// Представляет данные о человеке
	/// </summary>
	public class Person
	{
		/// <summary>
		/// Возвращает имя человека
		/// </summary>
		public string FirstName { get; private set; }

		/// <summary>
		/// Возвращает фамилию человека
		/// </summary>
		public string LastName { get; private set; }

		/// <summary>
		/// Возвращает возраст человека
		/// </summary>
		public int Age { get; private set; }

		/// <summary>
		/// Возвращает пол человека
		/// </summary>
		public Gender Gender { get; private set; }

		/// <summary>
		/// Инициализирует новый экземпляр класса <see cref="Person"/>
		/// </summary>
		/// <param name="firstName">Имя человека</param>
		/// <param name="lastName">Фамилия человека</param>
		/// <param name="age">Возраст человека</param>
		/// <param name="gender">Пол человека</param>
		public Person(string firstName, string lastName, int age, Gender gender)
		{
			if (firstName == null) throw new ArgumentNullException(nameof(firstName));
			if (lastName == null) throw new ArgumentNullException(nameof(lastName));
			if (age < 0 || age > 150) throw new ArgumentOutOfRangeException(nameof(age));

			FirstName = firstName;
			LastName = lastName;
			Age = age;
			Gender = gender;
		}

		/// <summary>
		/// Возвращает строковое представление человека
		/// </summary>
		/// <returns>Строка с данными о человеке</returns>
		public override string ToString()
		{
			return $"{LastName} {FirstName}, Возраст: {Age}, Пол: {Gender}";
		}

		/// <summary>
		/// Выводит данные о человеке на экран
		/// </summary>
		public void PrintToConsole()
		{
			Console.WriteLine($"Фамилия: {LastName}");
			Console.WriteLine($"Имя: {FirstName}");
			Console.WriteLine($"Возраст: {Age}");
			Console.WriteLine($"Пол: {Gender}");
		}

		/// <summary>
		/// Запрашивает у пользователя данные и создает на их основе нового человека
		/// </summary>
		/// <returns>Новый объект <see cref="Person"/></returns>
		public static Person ReadFromConsole()
		{
			string firstName;
			do
			{
				Console.Write("Введите имя: ");
				firstName = Console.ReadLine() ?? string.Empty;
			} while (string.IsNullOrWhiteSpace(firstName));

			string lastName;
			do
			{
				Console.Write("Введите фамилию: ");
				lastName = Console.ReadLine() ?? string.Empty;
			} while (string.IsNullOrWhiteSpace(lastName));

			int age = ReadAgeFromConsole();
			Gender gender = ReadGenderFromConsole();

			return new Person(firstName, lastName, age, gender);
		}

		/// <summary>
		/// Запрашивает у пользователя возраст с проверкой корректности ввода
		/// </summary>
		private static int ReadAgeFromConsole()
		{
			while (true)
			{
				Console.Write("Введите возраст: ");
				string? input = Console.ReadLine();

				if (int.TryParse(input, out int age) && age >= 0 && age <= 150)
				{
					return age;
				}

				Console.WriteLine("Ошибка: введите целое число от 0 до 150.");
			}
		}

		/// <summary>
		/// Запрашивает у пользователя пол с проверкой корректности ввода
		/// </summary>
		private static Gender ReadGenderFromConsole()
		{
			while (true)
			{
				Console.Write("Введите пол (M - мужской, F - женский): ");
				string? input = Console.ReadLine();

				if (input != null)
				{
					input = input.Trim().ToUpper();

					if (input == "M") return Gender.Male;
					if (input == "F") return Gender.Female;
				}

				Console.WriteLine("Ошибка: введите 'M' или 'F'.");
			}
		}
	}
}