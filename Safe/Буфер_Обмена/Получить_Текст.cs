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
			Int32
			Количество_Попыток = 3;

			const
			Int32
			Миллисекунд_Между_Попытками = 20;

			for (Int32 Попытка = 0; Попытка < Количество_Попыток; Попытка++)
			{
				string
				Текст;

				bool
				Результат =
				Попытка_Получения_Текста(out Текст);

				if (Результат == true)
				{
					return
					Текст;
				}
				else
				{
					Thread.Sleep(Миллисекунд_Между_Попытками);
				}
			}

			throw new Exception($"Не удалось получить текст из Буфера Обмена после {Количество_Попыток} попыток");
		}

		private
		static
		bool
		Попытка_Получения_Текста(out string Текст)
		{
			try
			{
				Текст =
				Clipboard.GetText(format: TextDataFormat.UnicodeText);

				return
				true;
			}
			catch (System.Runtime.InteropServices.ExternalException ExternalException)
			{
				if ((UInt32)ExternalException.ErrorCode == 0x800401D0)
				{
					Текст = null;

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
