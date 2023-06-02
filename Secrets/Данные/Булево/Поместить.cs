using System;




namespace Секреты
{
	public
	static
	partial
	class
	Булево
	{
		/// <summary>
		/// Помещает булево значение в массив байтов
		/// </summary>
		/// 
		/// <remarks>
		/// Один байт, содержащий 0x01 или 0x00
		/// </remarks>
		public
		static
		void
		Поместить
		(
			byte[] Массив_Байтов,
			ref Int32 Смещение,
			bool Значение
		)
		{
			if (Значение)
			{
				Массив_Байтов[Смещение] = 0x01;
			}
			else
			{
				Массив_Байтов[Смещение] = 0x00;
			}




			Смещение += sizeof(byte);
		}
	}
}
