using System;
using System.Globalization;
using System.Linq;

namespace Lb1
{
	/// <summary>
	/// Представляет данные о человеке
	/// </summary>
	public class Person
	{
		//TODO: XML
		// Статический экземпляр генератора случайных чисел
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
		public Person(string firstName, string lastName, int age, Gender gender)
		{
			//TODO: {}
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
		public override string ToString()
		{
			return $"{LastName} {FirstName}, Возраст: {Age}, Пол: {Gender}";
		}

		//TODO: remove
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
		/// Пол определяется автоматически по окончанию фамилии
		/// </summary>
		public static Person ReadFromConsole()
		{
			string firstName = ReadNameFromConsole("Введите имя: ");
			string lastName = ReadNameFromConsole("Введите фамилию: ");

			// Автоматически определяем пол по фамилии
			Gender gender = DetermineGenderByLastName(lastName);

			int age = ReadAgeFromConsole();

			return new Person(firstName, lastName, age, gender);
		}

		/// <summary>
		/// Создает объект <see cref="Person"/> со случайными данными
		/// //TODO: RSDN
		/// Имя и фамилия подбираются в соответствии со случайно выбранным полом
		/// </summary>
		public static Person GetRandomPerson()
		{
			Gender gender = (Gender)_random.Next(2);
			string firstName;
			string lastName;

			if (gender == Gender.Male)
			{
				//TODO: RSDN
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
		/// Определяет пол по окончанию фамилии (например, "Иванов" - Male, "Иванова" - Female)
		/// </summary>
		private static Gender DetermineGenderByLastName(string lastName)
		{
			// Проверяем последнюю букву фамилии
			char lastChar = char.ToLower(lastName[lastName.Length - 1]);

			// В русском языке женские фамилии обычно заканчиваются на 'а' или 'я'
			if (lastChar == 'а' || lastChar == 'я')
			{
				return Gender.Female;
			}

			// В противном случае считаем, что это мужская фамилия
			return Gender.Male;
		}

		//TODO: remove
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

				//TODO: RSDN
				Console.WriteLine("Ошибка: введите целое число от 0 до 150 (символы запрещены).");
			}
		}

		//TODO: remove
		/// <summary>
		/// Запрашивает у пользователя имя или фамилию с проверкой корректности
		/// </summary>
		private static string ReadNameFromConsole(string prompt)
		{
			while (true)
			{
				Console.Write(prompt);
				string? input = Console.ReadLine();

				if (string.IsNullOrWhiteSpace(input))
				{
					Console.WriteLine("Ошибка: строка не может быть пустой.");
					continue;
				}

				input = input.Trim();
				//TODO: RSDN
				bool isValid = input.All(c => char.IsLetter(c) || c == ' ' || c == '-');

				if (!isValid)
				{
					//TODO: RSDN
					Console.WriteLine("Ошибка: разрешены только русские или английские буквы, а также пробел и дефис.");
					continue;
				}

				return FormatToProperCase(input);
			}
		}

		//TODO: remove
		/// <summary>
		/// Приводит строку к правильному регистру, учитывая двойные имена и дефисы
		/// </summary>
		private static string FormatToProperCase(string input)
		{
			string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

			for (int i = 0; i < parts.Length; i++)
			{
				string[] subParts = parts[i].Split('-');

				for (int j = 0; j < subParts.Length; j++)
				{
					if (subParts[j].Length > 0)
					{
						//TODO: RSDN
						subParts[j] = char.ToUpper(subParts[j][0], CultureInfo.InvariantCulture) +
									  subParts[j].Substring(1).ToLower(CultureInfo.InvariantCulture);
					}
				}

				parts[i] = string.Join("-", subParts);
			}

			return string.Join(" ", parts);
		}
	}
}