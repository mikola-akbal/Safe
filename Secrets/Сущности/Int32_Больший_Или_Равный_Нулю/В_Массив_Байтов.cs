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
		/// Возвращает Int32, больший или равный нулю, как массив байтов
		/// </summary>
		public
		static
		byte[]
		В_Массив_Байтов(Int32 Значение)
		{
			if (Значение < 0)
			{
				throw new ArgumentException($"Значение ({Значение}) < 0");
			}




			byte[] Байты = BitConverter.GetBytes(Значение);

			return Байты;
		}
	}
}
