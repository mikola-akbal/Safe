using System;




namespace Секреты.Сущности
{
	public
	static
	partial
	class
	Int32_Больший_Или_Равный_Нулю
	{
		/// <summary>
		/// Читает и возвращает Int32, больший или равный нулю, из массива байтов
		/// </summary>
		/// 
		/// <remarks>
		/// Проверяет корректность значения Int32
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
