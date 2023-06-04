using System;
using Утилиты;




namespace Секреты.Типы
{
	public
	static
	partial
	class
	Guid
	{
		/// <summary>
		/// Читает и возвращает Guid из массива байтов
		/// </summary>
		public
		static
		System.Guid
		Прочитать
		(
			byte[] Массив_Байтов,
			ref Int32 Смещение
		)
		{
			var
			Guid =
			Преобразователь_Битов.В_Guid
			(
				Буфер: Массив_Байтов,
				Смещение: Смещение
			);

			Смещение += 16;




			return Guid;
		}
	}
}
