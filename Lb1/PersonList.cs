using Lb1;
using System;

namespace Lb1
{
	/// <summary>
	/// Абстракция списка для хранения объектов <see cref="Person"/>.
	/// </summary>
	public class PersonList
	{
		/// <summary>
		/// Внутренний массив для хранения элементов списка
		/// </summary>
		private Person[] _items;

		/// <summary>
		/// Текущее количество элементов в списке
		/// </summary>
		private int _count;

		/// <summary>
		/// Инициализирует новый экземпляр класса <see cref="PersonList"/>.
		/// </summary>
		public PersonList()
		{
			//TODO: to const
			//TODO: comments
			_items = new Person[4]; // Начальная емкость массива
			_count = 0;
		}

		/// <summary>
		/// Получает количество элементов в списке
		/// </summary>
		public int Count
		{
			get { return _count; }
		}

		/// <summary>
		/// Добавляет элемент в конец списка
		/// </summary>
		/// <param name="person">Объект <see cref="Person"/> для добавления </param>
		/// <exception cref="ArgumentNullException">Выбрасывается, если передан null </exception>
		public void Add(Person person)
		{
			if (person == null)
			{
				throw new ArgumentNullException(nameof(person));
			}

			// Если массив заполнен, увеличиваем его размер
			if (_count == _items.Length)
			{
				Resize();
			}

			_items[_count] = person;
			_count++;
		}

		/// <summary>
		/// Удаляет первый встреченный элемент из списка
		/// </summary>
		/// <param name="person">Объект <see cref="Person"/> для удаления </param>
		/// <returns>Возвращает true, если элемент был удален, иначе false </returns>
		public bool Remove(Person person)
		{
			int index = IndexOf(person);
			if (index != -1)
			{
				RemoveAt(index);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Удаляет элемент по указанному индексу
		/// </summary>
		/// <param name="index">Индекс удаляемого элемента </param>
		/// //TODO: RSDN
		/// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс вне допустимого диапазона </exception>
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= _count)
			{
				throw new ArgumentOutOfRangeException(nameof(index), "Неверный индекс.");
			}

			// Сдвигаем элементы влево, чтобы заполнить "дыру" после удаления
			for (int i = index; i < _count - 1; i++)
			{
				_items[i] = _items[i + 1];
			}

			_items[_count - 1] = null; // Очищаем последнюю ячейку
			_count--;
		}

		/// <summary>
		/// Возвращает элемент по указанному индексу
		/// </summary>
		/// <param name="index">Индекс элемента </param>
		/// <returns>Объект <see cref="Person"/> </returns>
		/// //TODO: RSDN
		/// <exception cref="ArgumentOutOfRangeException">Выбрасывается, если индекс вне допустимого диапазона </exception>
		public Person GetAt(int index)
		{
			if (index < 0 || index >= _count)
			{
				//TODO: RSDN
				throw new ArgumentOutOfRangeException(nameof(index), "Неверный индекс.");
			}
			return _items[index];
		}

		/// <summary>
		/// Возвращает индекс указанного элемента
		/// </summary>
		/// <param name="person">Объект <see cref="Person"/> для поиска </param>
		/// <returns>Индекс элемента или -1, если элемент не найден </returns>
		/// <exception cref="ArgumentNullException">Выбрасывается, если передан null </exception>
		public int IndexOf(Person person)
		{
			if (person == null)
			{
				throw new ArgumentNullException(nameof(person));
			}

			for (int i = 0; i < _count; i++)
			{
				if (_items[i].Equals(person))
				{
					return i;
				}
			}
			return -1;
		}

		/// <summary>
		/// Очищает список
		/// </summary>
		public void Clear()
		{
			//TODO: to const
			_items = new Person[4];
			_count = 0;
		}

		/// <summary>
		/// Выводит все элементы списка в консоль
		/// </summary>
		public void PrintAll()
		{
			if (_count == 0)
			{
				Console.WriteLine("  [Список пуст]");
				return;
			}

			for (int i = 0; i < _count; i++)
			{
				// Благодаря переопределенному ToString() в классе Person, 
				// вывод будет красивым и читаемым
				Console.WriteLine($"  {i + 1}. {_items[i]}");
			}
		}

		/// <summary>
		/// Увеличивает емкость внутреннего массива в два раза
		/// </summary>
		private void Resize()
		{
			//TODO: to const
			int newLength = _items.Length * 2;
			Person[] newArray = new Person[newLength];

			// Копируем старые элементы в новый массив
			Array.Copy(_items, newArray, _count);
			_items = newArray;
		}
	}
}