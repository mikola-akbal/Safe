using System;
using System.Collections.Generic;




namespace Сейф
{
	/// <summary>
	/// Словарь "Строка -> Количество вхождений"
	/// </summary>
	public
	partial
	class
	Словарь
	{
		/// <summary>
		/// Dictionary, на основе которого реализован Словарь
		/// </summary>
		private
		readonly
		Dictionary<string, Int64>
		Dictionary;




		public
		Словарь()
		{
			Dictionary =
			new Dictionary<string, Int64>();
		}




		public
		Словарь(int Начальная_Ёмкость)
		{
			Dictionary =
			new Dictionary<string, Int64>
			(
				capacity:	Начальная_Ёмкость
			);
		}
	}
}
