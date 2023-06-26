using System;




namespace Сейф
{
	public
	static
	class
	Расширение_String
	{
		/// <summary>
		/// Создаёт и возвращает полную копию строки
		/// </summary>
		/// 
		/// <param name="String">Строка, не равная null</param>
		public
		static
		string
		Полная_Копия(this String String)
		{
			if (String == null)
			{
				throw
				new
				ArgumentNullException("String == null");
			}




			Int32
			Длина_String =
			String.Length;




			String
			Полная_Копия;

			unsafe
			{
				fixed (Char * Указатель_На_String = String)
				{
					Полная_Копия =
					new String
					(
						value:			Указатель_На_String,
						startIndex:		0,
						length:			Длина_String
					);
				}
			}




			return
			Полная_Копия;
		}
	}
}
