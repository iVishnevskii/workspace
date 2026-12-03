using System;

namespace Lb1
{
	//TODO: разделить проекты
	/// <summary>
	/// Главный класс программы
	/// </summary>
	public class Program
	{
		/// <summary>
		/// Точка входа в программу
		/// </summary>
		/// <param name="args">Аргументы командной строки</param>
		private static void Main(string[] args)
		{
			bool continueLoop = true;

			while (continueLoop)
			{
				// Очищаем консоль перед каждым новым циклом
				Console.Clear(); 

				Console.WriteLine("Ввод данных о человеке");

				Person newPerson = Person.ReadFromConsole();

				Console.WriteLine("\nВывод введенных данных");

				newPerson.PrintToConsole();

				Console.WriteLine("\nПроверка генерации случайного человека");

				Person randomPerson = Person.GetRandomPerson();

				randomPerson.PrintToConsole();

				Console.Write("\nХотите выйти? (Y/N): ");
				string? answer = Console.ReadLine();

				// Если пользователь ввел 'Y' или 'y' (или 'Д'/'д' для русского), выходим из цикла
				if (!string.IsNullOrEmpty(answer) &&
					(answer.Trim().ToUpper() == "Y" || answer.Trim().ToUpper() == "Д"))
				{
					continueLoop = false;
				}
			}

		}
	}
}