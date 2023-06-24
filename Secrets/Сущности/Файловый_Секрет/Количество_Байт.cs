using System;




namespace Секреты.Сущности
{
	public
	partial
	class
	Файловый_Секрет
	{
		/// <summary>
		/// Возвращает количество байт в Значении Файлового Секрета
		/// </summary>
		public
		Int64
		Количество_Байт()
		{
			return
			Значение.LongLength;
		}
	}
}
