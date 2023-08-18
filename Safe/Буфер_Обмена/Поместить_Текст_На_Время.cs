using Safe.Формы;
using Потоки;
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




			Отменить_Все_Task_Удаления();

			Создать_Task_Удаления
			(
				Текст,
				Миллисекунды
			);
		}




		private
		static
		Конкурентный_Пул<CancellationTokenSource>
		токены_отмены =
		null;




		private
		static
		Конкурентный_Пул<CancellationTokenSource>
		Токены_Отмены
		{
			get
			{
				if (токены_отмены == null)
				{
					токены_отмены =
					new
					Конкурентный_Пул<CancellationTokenSource>();
				}




				return
				токены_отмены;
			}
		}




		private
		static
		void
		Создать_Task_Удаления
		(
			string Текст,
			Int32 Миллисекунды
		)
		{
			var
			CancellationTokenSource =
			new
			CancellationTokenSource();




			Токены_Отмены.Поместить(CancellationTokenSource);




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
						Миллисекунды,
						CancellationTokenSource.Token
					)
				)
			);
		}




		private
		static
		void
		Отменить_Все_Task_Удаления()
		{
			CancellationTokenSource
			CancellationTokenSource;




			while (Токены_Отмены.Получить(out CancellationTokenSource) == true)
			{
				CancellationTokenSource.Cancel();
			}
		}




		private
		static
		async
		Task
		Удалить_Текст_Спустя_Время_Async
		(
			string Текст,
			Int32 Миллисекунды,
			CancellationToken CancellationToken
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




				try
				{
					await
					Task.Delay
					(
						millisecondsDelay:		Миллисекунды,
						cancellationToken:		CancellationToken
					);
				}
				catch (TaskCanceledException)
				{
					return;
				}




				if (CancellationToken.IsCancellationRequested == true)
				{
					return;
				}




				Удалить_Текст_Главным_Потоком(Текст);
			}
			catch (Exception Исключение)
			{
				Журнал.Исключение(Исключение);
			}
		}




		private
		static
		void
		Удалить_Текст_Главным_Потоком(string Текст)
		{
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
							Удалить_Текст(Текст)
						)
					);
				}
				else
				{
					Удалить_Текст(Текст);
				}
			}
		}




		/// <remarks>
		/// Метод должен быть вызван главным потоком
		/// </remarks>
		private
		static
		void
		Удалить_Текст(string Текст)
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
