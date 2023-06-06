namespace Секреты.Типы
{
	public
	static
	partial
	class
	Массив_Байтов
	{
		/// <summary>
		/// Создаёт и возвращает полную копию массива байтов
		/// </summary>
		public
		static
		byte[]
		Полная_Копия(byte[] Массив_Байтов)
		{
			if (Массив_Байтов == null)
			{
				return null;
			}




			byte[]
			Полная_Копия =
			(byte[])Массив_Байтов.Clone();




			return Полная_Копия;
		}
	}
}
