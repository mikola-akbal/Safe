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
			if (Строка == null)
			{
				throw
				new
				ArgumentNullException($"Строка == null");
			}

			if (Фильтр == null)
			{
				throw
				new
				ArgumentNullException($"Фильтр == null");
			}




			if (Фильтр == String.Empty)
			{
				return
				true;
			}




			if (Строка == String.Empty)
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
