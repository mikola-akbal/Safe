using System;




namespace Сейф.Сущности
{
	public
	partial
	class
	Строковый_Секрет
	{
		/// <summary>
		/// Подсчитывает и возвращает суммарный размер всех строк в Строковом Секрете
		/// </summary>
		public
		Int64
		Размер_Строк()
		{
			Int64
			Размер =
			0;




			Размер +=
			Имя.Length * sizeof(Char);




			Размер +=
			Значение.Length * sizeof(Char);




			Размер +=
			Комментарий.Length * sizeof(Char);




			return
			Размер;
		}
	}
}
