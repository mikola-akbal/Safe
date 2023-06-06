using System;




namespace Секреты.Типы
{
	public
	static
	partial
	class
	Строка
	{
		/// <summary>
		/// Создаёт и возвращает полную копию строки
		/// </summary>
		public
		static
		string
		Полная_Копия(string Строка)
		{
			if (Строка == null)
			{
				return null;
			}




			Int32
			Длина_Строки =
			Строка.Length;




			String
			Полная_Копия;

			unsafe
			{
				fixed (Char * Указатель_На_Строку = Строка)
				{
					Полная_Копия =
					new String
					(
						value: Указатель_На_Строку,
						startIndex: 0,
						length: Длина_Строки
					);
				}
			}




			return Полная_Копия;
		}
	}
}
