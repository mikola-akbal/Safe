using System;
using System.Collections.Generic;
using System.Linq;




namespace Секреты
{
	public
	partial
	class
	Папка
	{
		/// <summary>
		/// Возвращает bool - одинаковы ли Папки
		/// </summary>
		public
		bool
		Одинаковая(Папка Сравниваемая)
		{
			if (Id != Сравниваемая.Id)
			{
				return false;
			}

			if (Имя != Сравниваемая.Имя)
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
