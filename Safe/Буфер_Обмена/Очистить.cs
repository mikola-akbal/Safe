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
			const
			Int32
			Количество_Попыток = 3;

			const
			Int32
			Миллисекунд_Между_Попытками = 20;

			for (Int32 Попытка = 0; Попытка < Количество_Попыток; Попытка++)
			{
				bool
				Результат =
				Попытка_Очищения();

				if (Результат == true)
				{
					return;
				}
				else
				{
					Thread.Sleep(Миллисекунд_Между_Попытками);
				}
			}

			throw new Exception($"Не удалось очистить Буфер Обмена после {Количество_Попыток} попыток");
		}

		private
		static
		bool
		Попытка_Очищения()
		{
			try
			{
				Clipboard.Clear();

				return
				true;
			}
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
