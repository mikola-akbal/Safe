using System;
using System.Text;




namespace Секреты
{
	public
	partial
	class
	Данные
	{
		/// <summary>
		/// Возвращает Данные в виде массива байтов
		/// </summary>
		public
		byte[]
		В_Массив_Байтов()
		{
			var Дерево_Байтов = В_Дерево_Байтов();

			byte[] Массив_Байтов = Дерево_Байтов.Сформировать_Массив();

			return Массив_Байтов;
		}
	}
}
