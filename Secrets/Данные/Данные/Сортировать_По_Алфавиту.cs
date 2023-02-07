using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Секреты
{
	public partial class Данные
	{
		public void Сортировать_По_Алфавиту()
		{
			Группы.Sort(Сортировка_По_Алфавиту);

			foreach (var Группа in Группы)
			{
				Группа.Сортировать_По_Алфавиту();
			}
		}

		private static int Сортировка_По_Алфавиту(Группа Первая, Группа Вторая)
		{
			return string.Compare(Первая.Имя, Вторая.Имя, ignoreCase: true);
		}
	}
}
