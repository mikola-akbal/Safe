using Утилиты;




namespace Safe
{
	public
	static
	partial
	class
	Буфер_Обмена
	{
		/// <summary>
		/// Помещает текст в Буфер Обмена на время
		/// </summary>
		public
		static
		void
		Поместить_Текст_На_Время
		(
			string Текст,
			Int32 Миллисекунды
		)
		{
			if
			(
				Текст == null ||
				Текст == String.Empty
			)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Текст);




			Task.Run
			(
				new
				Action
				(
					async
					()
					=>
					await
					Удалить_Текст_Спустя_Время_Async
					(
						Текст,
						Миллисекунды
					)
				)
			);
		}




		private
		static
		async
		Task
		Удалить_Текст_Спустя_Время_Async
		(
			string Текст,
			Int32 Миллисекунды
		)
		{
			try
			{
				if (Миллисекунды == Timeout.Infinite)
				{
					return;
				}

				if (Миллисекунды < Timeout.Infinite)
				{
					throw
					new
					ArgumentOutOfRangeException($"Миллисекунды ({Миллисекунды}) < Timeout.Infinite ({Timeout.Infinite})");
				}




				await
				Task.Delay(Миллисекунды);




				// В Буфере Обмена уже нет текста

				if (Clipboard.ContainsText() == false)
				{
					return;
				}




				string
				Текст_В_Буфере_Обмена =
				Clipboard.GetText(format: TextDataFormat.UnicodeText);




				if (Текст_В_Буфере_Обмена == Текст)
				{
					Clipboard.Clear();
				}
			}
			catch (Exception Исключение)
			{
				Журнал.Исключение(Исключение);
			}
		}
	}
}
