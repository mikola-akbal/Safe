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
			Int32
			Количество_Попыток = 3;

			const
			Int32
			Миллисекунд_Между_Попытками = 20;

			for (Int32 Попытка = 0; Попытка < Количество_Попыток; Попытка++)
			{
				bool
				Содержит_Текст;

				bool
				Результат =
				Попытка_Определения_Содержит_Ли_Буфер_Обмена_Текст(out Содержит_Текст);

				if (Результат == true)
				{
					return
					Содержит_Текст;
				}
				else
				{
					Thread.Sleep(Миллисекунд_Между_Попытками);
				}
			}

			throw new Exception($"Не удалось определить содержит ли Буфер Обмена текст после {Количество_Попыток} попыток");
		}

		private
		static
		bool
		Попытка_Определения_Содержит_Ли_Буфер_Обмена_Текст(out bool Содержит_Текст)
		{
			try
			{
				Содержит_Текст =
				Clipboard.ContainsText();

				return
				true;
			}
			catch (System.Runtime.InteropServices.ExternalException ExternalException)
			{
				if ((UInt32)ExternalException.ErrorCode == 0x800401D0)
				{
					Содержит_Текст = false;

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
