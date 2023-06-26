using System;




namespace Сейф.Версия_4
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
		public
		static
		DateTime
		Прочитать
		(
			byte[] Массив_Байтов,
			ref Int32 Смещение
		)
		{
			Int64 Тики;

			unsafe
			{
				fixed (byte * Указатель_На_Массив_Байтов = Массив_Байтов)
				{
					Тики = *(Int64 *)(Указатель_На_Массив_Байтов + Смещение);
				}
			}

			Смещение += sizeof(Int64);




			DateTime Время = new DateTime(ticks: Тики,
										  kind: DateTimeKind.Utc);

			return Время;
		}
	}
}
