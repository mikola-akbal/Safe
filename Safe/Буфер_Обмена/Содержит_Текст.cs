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
			const
			int
			Количество_Попыток =
			4 * 10;




			for (int Индекс = 0; Индекс < Количество_Попыток; Индекс++)
			{
				try
				{
					bool
					Содержит_Текст =
					Clipboard.ContainsText();

					return
					Содержит_Текст;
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
				message:	$"Не удалось выяснить содержит ли буфер обмена текст после {Количество_Попыток} попыток",
				errorCode:	unchecked((int)0x800401D0)
			);
		}
	}
}
