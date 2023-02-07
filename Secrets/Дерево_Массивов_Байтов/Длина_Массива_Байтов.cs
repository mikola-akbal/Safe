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
		/// Возвращает длину массива байтов, который это дерево представляет
		/// </summary>
		public Int64 Длина_Массива_Байтов()
		{
			Int64 Длина = 0;

			foreach (object Элемент in Список)
			{
				if (Элемент is Дерево_Массивов_Байтов)
				{
					var Узел = Элемент as Дерево_Массивов_Байтов;

					Длина += Узел.Длина_Массива_Байтов();
				}
				else if (Элемент is byte[])
				{
					byte[] Лист = Элемент as byte[];

					Длина += Лист.LongLength;
				}
			}




			return Длина;
		}
	}
}
