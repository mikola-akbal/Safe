using System;




namespace Сейф
{
	public
	partial
	class
	Словарь
	{
		/// <summary>
		/// Возвращает bool - содержит ли Словарь указанную Строку
		/// </summary>
		public
		bool
		Содержит_Строку(string Строка)
		{
			if (Строка == null)
			{
				throw
				new
				ArgumentNullException("Строка == null");
			}




			return
			Dictionary.ContainsKey(Строка);
		}
	}
}
