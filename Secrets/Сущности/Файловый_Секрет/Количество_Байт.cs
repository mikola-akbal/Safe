using System;




namespace Секреты.Сущности
{
	public
	partial
	class
	Файловый_Секрет
	{
		/// <summary>
		/// Возвращает количество байт в Теле Файла
		/// </summary>
		public
		Int64
		Количество_Байт()
		{
			return
			Тело_Файла.LongLength;
		}
	}
}
