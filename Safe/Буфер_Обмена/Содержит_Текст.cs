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
		/// Определяет содержит ли Буфер Обмена текст
		/// </summary>
		private
		static
		bool
		Содержит_Текст()
		{
			try
			{
				bool
				Содержит_Текст =
				Clipboard.ContainsText();

				return
				Содержит_Текст;
			}
			// Погашаем исключение,
			// которое возникает при попытке использовать Буфер Обмена,
			// если другой процесс заблокировал его
			catch (System.Runtime.InteropServices.ExternalException ExternalException)
			{
				if ((UInt32)ExternalException.ErrorCode == 0x800401D0)
				{
					return
					false;
				}
				else
				{
					throw;
				}
			}
		}
	}
}
