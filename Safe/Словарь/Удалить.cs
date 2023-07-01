using System;




namespace Сейф
{
	public
	partial
	class
	Словарь
	{
		/// <summary>
		/// Удаляет из Словаря Строку, если она есть
		/// </summary>
		public
		void
		Удалить(string Строка)
		{
			if (Строка == null)
			{
				throw
				new
				ArgumentNullException("Строка == null");
			}




			Dictionary.Remove
			(
				key:	Строка
			);
		}
	}
}
