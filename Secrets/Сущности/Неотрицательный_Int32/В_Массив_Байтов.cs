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
		/// Возвращает Неотрицательный Int32 как массив байтов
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
