using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace Секреты
{
	public partial class Группа
	{
		/// <summary>
		/// Проверяет одинаковы ли группы
		/// </summary>
		public bool Одинаковая(Группа Сравниваемая)
		{
			if ((Id != Сравниваемая.Id) ||
				(Имя != Сравниваемая.Имя))
			{
				return false;
			}

			if (Записи.Count != Сравниваемая.Записи.Count)
			{
				return false;
			}

			foreach (var Запись in Записи)
			{
				var Сравниваемая_Запись = Сравниваемая.Записи.Where(p => p.Id == Запись.Id).FirstOrDefault();

				if (Сравниваемая_Запись == null)
				{
					return false;
				}

				if (!Запись.Одинаковая(Сравниваемая_Запись))
				{
					return false;
				}
			}

			return true;
		}
	}
}
