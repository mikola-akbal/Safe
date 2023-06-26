using System;




namespace Сейф
{
	public
	static
	class
	Расширение_ByteArray
	{
		/// <summary>
		/// Создаёт и возвращает полную копию массива байтов
		/// </summary>
		/// 
		/// <param name="Массив">Массив, не равный null</param>
		public
		static
		byte[]
		Полная_Копия(this byte[] Массив)
		{
			if (Массив == null)
			{
				throw
				new
				ArgumentNullException("Массив_Байтов == null");
			}




			byte[]
			Полная_Копия =
			(byte[])Массив.Clone();




			return
			Полная_Копия;
		}
	}
}
