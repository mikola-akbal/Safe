using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Секреты
{
	public partial class Дерево_Массивов_Байтов
	{
		/// <summary>
		/// Добавляет в конец списка узлов и листьев новый лист
		/// </summary>
		/// 
		/// <param name="Лист">Добавляемый лист, НЕ может быть равен null</param>
		public void Добавить_В_Конец(byte[] Лист)
		{
			if (Лист == null)
			{
				throw new ArgumentNullException("Лист == null");
			}

			Список.Add(Лист);
		}




		/// <summary>
		/// Добавляет в конец списка узлов и листьев новый узел
		/// </summary>
		/// 
		/// <param name="Узел">Добавляемый узел, НЕ может быть равен null</param>
		public void Добавить_В_Конец(Дерево_Массивов_Байтов Узел)
		{
			if (Узел == null)
			{
				throw new ArgumentNullException("Узел == null");
			}

			Список.Add(Узел);
		}
	}
}
