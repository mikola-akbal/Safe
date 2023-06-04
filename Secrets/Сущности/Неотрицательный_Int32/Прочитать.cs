using System;




namespace Секреты.Сущности
{
	public
	static
	partial
	class
	Неотрицательный_Int32
	{
		/// <summary>
		/// Читает и возвращает Неотрицательный Int32 из массива байтов
		/// </summary>
		/// 
		/// <remarks>
		/// Проверяет неотрицателен ли прочитанный Int32
		/// </remarks>
		public
		static
		Int32
		Прочитать
		(
			byte[] Массив_Байтов,
			ref Int32 Смещение
		)
		{
			Int32
			Значение =
			BitConverter.ToInt32
			(
				value: Массив_Байтов,
				startIndex: Смещение
			);




			Смещение += sizeof(Int32);




			if (Значение < 0)
			{
				throw new Exception($"Значение ({Значение}) < 0");
			}




			return Значение;
		}
	}
}
