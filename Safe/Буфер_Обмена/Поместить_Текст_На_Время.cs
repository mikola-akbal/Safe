using Safe.Формы;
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
		/// 
		/// <remarks>
		/// TODO: сделать, чтобы отсчёт времени удаления был для последнего помещения текста в буфер,
		/// а не для первого. Сейчас, задача удаления запускается после каждого помещения текста в буфер,
		/// но удалит первая из них, остальные не обнаружат текст в буфере. Из-за этого сокращается
		/// эффективное время пребывания. Если подождать и кликнуть "Скопировать" снова -
		/// с точки зрения пользователя получится, что текст будет в буфере недолго.
		/// </remarks>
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




				var
				Form_Главная =
				Формы.Form_Главная.Найти();




				if (Form_Главная != null)
				{
					if (Form_Главная.InvokeRequired)
					{
						Form_Главная.Invoke
						(
							new Action
							(
								()
								=>
								Удалить_Текст_Спустя_Время
								(
									Текст,
									Миллисекунды
								)
							)
						);
					}
					else
					{
						Удалить_Текст_Спустя_Время
						(
							Текст,
							Миллисекунды
						);
					}
				}
			}
			catch (Exception Исключение)
			{
				Журнал.Исключение(Исключение);
			}
		}




		/// <remarks>
		/// Нужно вызвать основным потоком
		/// </remarks>
		private
		static
		void
		Удалить_Текст_Спустя_Время
		(
			string Текст,
			Int32 Миллисекунды
		)
		{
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
	}
}
