using System;




namespace Секреты
{
	public
	static
	partial
	class
	Время_UTC
	{
		/// <summary>
		/// Возвращает Время UTC как массив байтов
		/// </summary>
		public
		static
		byte[]
		В_Массив_Байтов(DateTime Время)
		{
			if (Время.Kind != DateTimeKind.Utc)
			{
				throw new ArgumentException($"Время.Kind ({Время.Kind}) != DateTimeKind.Utc");
			}




			// Возвращаем число тиков - время UTC
			byte[] Байты_Тиков = BitConverter.GetBytes((Int64)Время.Ticks);

			return Байты_Тиков;
		}
	}
}
