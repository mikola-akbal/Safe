namespace
Safe
{
	public
	static
	partial
	class
	Буфер_Обмена
	{
		/// <summary>
		/// Получает текст из Буфера Обмена
		/// </summary>
		private
		static
		string
		Получить_Текст()
		{
			try
			{
				string
				Текст =
				Clipboard.GetText(format: TextDataFormat.UnicodeText);

				return
				Текст;
			}
			// Погашаем исключение,
			// которое возникает при попытке использовать Буфер Обмена,
			// если другой процесс заблокировал его
			catch (System.Runtime.InteropServices.ExternalException ExternalException)
			{
				if ((UInt32)ExternalException.ErrorCode == 0x800401D0)
				{
					return
					null;
				}
				else
				{
					throw;
				}
			}
		}
	}
}
