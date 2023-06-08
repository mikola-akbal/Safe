using System;
using Утилиты;




namespace Секреты
{
	/// <summary>
	/// Фильтр
	/// </summary>
	public
	static
	class
	Фильтр
	{
		/// <summary>
		/// Возвращает bool - соответствует ли Строка Фильтру
		/// </summary>
		public
		static
		bool
		Строка_Соответствует
		(
			string Строка,
			string Фильтр
		)
		{
			if (Фильтр == null)
			{
				return
				true;
			}

			if (Фильтр == "")
			{
				return
				true;
			}




			if (Строка == null)
			{
				return
				false;
			}




			return
			Строка.Содержит
			(
				Фильтр,
				StringComparison.InvariantCultureIgnoreCase
			);
		}
	}
}
