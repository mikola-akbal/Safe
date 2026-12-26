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
		/// Очищает текст в Буфере Обмена
		/// </summary>
		private
		static
		void
		Очистить()
		{
			try
			{
				Clipboard.Clear();
			}
			// Погашаем исключение,
			// которое возникает при попытке использовать Буфер Обмена,
			// если другой процесс заблокировал его
			catch (System.Runtime.InteropServices.ExternalException ExternalException)
			{
				if ((UInt32)ExternalException.ErrorCode == 0x800401D0)
				{
					return;
				}
				else
				{
					throw;
				}
			}
		}
	}
}
