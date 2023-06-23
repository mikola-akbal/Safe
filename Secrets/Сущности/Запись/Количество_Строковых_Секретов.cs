using System;




namespace Секреты.Сущности
{
	public
	partial
	class
	Запись
	{
		/// <summary>
		/// Возвращает количество всех Строковых Секретов в Записи
		/// </summary>
		public
		Int32
		Количество_Строковых_Секретов()
		{
			return
			Строковые_Секреты.Count;
		}
	}
}
