using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Секреты
{
	public partial class Данные
	{
		/// <summary>
		/// Проверяет одинаковы ли данные
		/// </summary>
		public bool Одинаковые(Данные Сравниваемые)
		{
			if (Последнее_Сохранение != Сравниваемые.Последнее_Сохранение)
			{
				return false;
			}

			if (Группы.Count != Сравниваемые.Группы.Count)
			{
				return false;
			}

			foreach (var Группа in Группы)
			{
				var Сравниваемая_Группа = Сравниваемые.Группы.Where(p => p.Id == Группа.Id).FirstOrDefault();

				if (Сравниваемая_Группа == null)
				{
					return false;
				}

				if (!Группа.Одинаковая(Сравниваемая_Группа))
				{
					return false;
				}
			}

			return true;
		}
	}
}
