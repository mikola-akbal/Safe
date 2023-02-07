using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Секреты
{
	public partial class Группа
	{
		public void Сортировать_По_Алфавиту()
		{
			Записи.Sort(Сортировка_По_Алфавиту);
		}

		private static int Сортировка_По_Алфавиту(Запись Первая, Запись Вторая)
		{
			return string.Compare(Первая.Имя, Вторая.Имя, ignoreCase: true);
		}
	}
}
