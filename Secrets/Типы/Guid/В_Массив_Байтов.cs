namespace Секреты.Типы
{
	public
	static
	partial
	class
	Guid
	{
		/// <summary>
		/// Возвращает Guid как массив байтов
		/// </summary>
		public
		static
		byte[]
		В_Массив_Байтов(System.Guid Guid)
		{
			return
			Guid.ToByteArray();
		}
	}
}
