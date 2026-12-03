using System;

namespace Lb1
{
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
			Console.WriteLine("Ввод данных о человеке");

			// Вызываем статический метод класса Person для чтения с клавиатуры
			Person newPerson = Person.ReadFromConsole();

			Console.WriteLine("\nВывод введенных данных");

			// Вызываем метод самого объекта для вывода на экран
			newPerson.PrintToConsole();

			Console.WriteLine("\nПроверка генерации случайного человека");

			// Вызываем статический метод для генерации случайного человека
			Person randomPerson = Person.GetRandomPerson();

			randomPerson.PrintToConsole();

			Console.WriteLine("\nНажмите любую клавишу для выхода...");
			Console.ReadKey();
		}
	}
}