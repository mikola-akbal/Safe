using System;




namespace Сейф.Версия_4
{
	public
	static
	partial
	class
	Булево
	{
		/// <summary>
		/// Читает и возвращает булево из массива байтов
		/// </summary>
		/// 
		/// <remarks>
		/// Один байт, содержащий 0x01 или 0x00
		/// </remarks>
		public
		static
		bool
		Прочитать
		(
			byte[] Массив_Байтов,
			ref Int32 Смещение
		)
		{
			byte Значение = Массив_Байтов[Смещение];

			Смещение += sizeof(byte);




			if (Значение == 0x01)
			{
				return true;
			}
			else if (Значение == 0x00)
			{
				return false;
			}
			else
			{
				throw new ArgumentException($"При чтении булева встречено неизвестное значение: {Значение}");
			}
		}
	}
}
