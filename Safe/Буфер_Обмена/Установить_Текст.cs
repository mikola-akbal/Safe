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
		/// Устанавливает текст в Буфере Обмена
		/// </summary>
		private
		static
		void
		Установить_Текст(string Текст)
		{
			try
			{
				Clipboard.SetText(Текст);
			}
			// Погашаем исключение,
			// которое возникает при попытке установить текст в Буфер Обмена, если другой процесс заблокировал его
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
