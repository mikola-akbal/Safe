using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;




namespace Секреты
{
	public
	partial
	class
	Данные
	{
		/// <summary>
		/// Возвращает bool - одинаковы ли данные
		/// </summary>
		public
		bool
		Одинаковые(Данные Сравниваемые)
		{
			if (Последнее_Сохранение != Сравниваемые.Последнее_Сохранение)
			{
				return false;
			}

			if (Папки.Count != Сравниваемые.Папки.Count)
			{
				return false;
			}

			foreach (var Папка in Папки)
			{
				var Сравниваемая_Папка = Сравниваемые.Папки.Where(p => p.Id == Папка.Id).FirstOrDefault();

				if (Сравниваемая_Папка == null)
				{
					return false;
				}

				if (!Папка.Одинаковая(Сравниваемая_Папка))
				{
					return false;
				}
			}

			return true;
		}
	}
}
