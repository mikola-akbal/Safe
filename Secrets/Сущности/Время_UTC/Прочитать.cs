using System;




namespace Секреты.Сущности
{
	public
	static
	partial
	class
	Время_UTC
	{
		/// <summary>
		/// Читает и возвращает Время UTC из массива байтов
		/// </summary>
		/// 
		/// <remarks>
		/// 8 байт, представляющие Int64 с числом тиков
		/// </remarks>
		public
		static
		DateTime
		Прочитать
		(
			byte[] Массив_Байтов,
			ref Int32 Смещение
		)
		{
			Int64
			Тики =
			BitConverter.ToInt64
			(
				value: Массив_Байтов,
				startIndex: Смещение
			);




			Смещение += sizeof(Int64);




			DateTime
			Время =
			new DateTime
			(
				ticks: Тики,
				kind: DateTimeKind.Utc
			);




			return Время;
		}
	}
}
