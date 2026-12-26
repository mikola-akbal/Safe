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
			const
			int
			Количество_Попыток =
			4 * 10;




			for (int Индекс = 0; Индекс < Количество_Попыток; Индекс++)
			{
				try
				{
					string
					Текст =
					Clipboard.GetText(format: TextDataFormat.UnicodeText);

					return
					Текст;
				}
				// Исключение, которое возникает при попытке использовать Буфер Обмена,
				// если другой процесс заблокировал его
				catch (System.Runtime.InteropServices.ExternalException ExternalException)
				{
					if ((UInt32)ExternalException.ErrorCode == 0x800401D0)
					{
						Thread.Sleep(100);

						// Съедаем исключение
						// К следующей попытке
					}
					else
					{
						throw;
					}
				}
			}




			throw
			new
			System.Runtime.InteropServices.ExternalException
			(
				message:	$"Не удалось получить текст из буфера обмена после {Количество_Попыток} попыток",
				errorCode:	unchecked((int)0x800401D0)
			);
		}
	}
}
