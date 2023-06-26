using System;




namespace Сейф.Версия_4
{
	public
	static
	partial
	class
	Строка
	{
		/// <summary>
		/// Читает и возвращает строку из массива байтов
		/// </summary>
		/// 
		/// <remarks>
		/// В случае строки нулевой длины возвращает null
		/// </remarks>
		public
		static
		string
		Прочитать
		(
			byte[] Массив_Байтов,
			ref Int32 Смещение
		)
		{
			Int32 Длина_В_Знаках_UTF_16_LE = BitConverter.ToInt32(Массив_Байтов, startIndex: Смещение);

			if (Длина_В_Знаках_UTF_16_LE < 0)
			{
				throw new Exception($"Длина_В_Знаках_UTF_16_LE ({Длина_В_Знаках_UTF_16_LE}) < 0");
			}

			Смещение += sizeof(Int32);




			// Пустая строка - возвращаем null
			if (Длина_В_Знаках_UTF_16_LE == 0)
			{
				return null;
			}




			string Строка;

			unsafe
			{
				fixed (byte * Указатель_На_Массив_Байтов = Массив_Байтов)
				{
					Char * Указатель_На_Строку = (Char *)(Указатель_На_Массив_Байтов + Смещение);

					Строка = new String(value: Указатель_На_Строку,
										startIndex: 0,
										length: Длина_В_Знаках_UTF_16_LE);
				}
			}

			Смещение += Длина_В_Знаках_UTF_16_LE * sizeof(Char);




			return Строка;
		}
	}
}
