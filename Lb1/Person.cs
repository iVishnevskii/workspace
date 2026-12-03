using System;

namespace Lb1
{
	/// <summary>
	/// Представляет данные о человеке
	/// </summary>
	public class Person
	{
		// Статический экземпляр Random для генерации случайных данных
		// Создается один раз на весь класс
		private static readonly Random _random = new Random();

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
		/// Создает объект <see cref="Person"/> со случайными данными
		/// Имя и фамилия подбираются в соответствии со случайно выбранным полом
		/// </summary>
		/// <returns>Новый человек со случайными данными</returns>
		public static Person GetRandomPerson()
		{
			// 1. Сначала случайно определяем пол
			Gender gender = (Gender)_random.Next(2);

			string firstName;
			string lastName;

			// 2. В зависимости от пола выбираем имя и фамилию из соответствующих массивов
			if (gender == Gender.Male)
			{
				string[] maleFirstNames = { "Иван", "Петр", "Алексей", "Дмитрий" };
				string[] maleLastNames = { "Иванов", "Петров", "Кузнецов", "Соколов" };

				firstName = maleFirstNames[_random.Next(maleFirstNames.Length)];
				lastName = maleLastNames[_random.Next(maleLastNames.Length)];
			}
			else
			{
				string[] femaleFirstNames = { "Анна", "Мария", "Ольга", "Елена" };
				string[] femaleLastNames = { "Смирнова", "Сидорова", "Попова", "Михайлова" };

				firstName = femaleFirstNames[_random.Next(femaleFirstNames.Length)];
				lastName = femaleLastNames[_random.Next(femaleLastNames.Length)];
			}

			int age = _random.Next(18, 81);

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