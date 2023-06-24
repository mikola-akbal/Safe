using System;




namespace Секреты.Сущности
{
	public
	partial
	class
	Запись
	{
		/// <summary>
		/// Возвращает количество всех Файловых Секретов в Записи
		/// </summary>
		public
		Int32
		Количество_Файловых_Секретов()
		{
			return
			Файловые_Секреты.Count;
		}
	}
}
