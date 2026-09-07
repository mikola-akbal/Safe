using Safe.Формы;
using Потоки;
using Утилиты;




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
		/// Task удаления
		/// </summary>
		private
		static
		class
		Task_Удаления
		{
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




			public
			static
			void
			Создать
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




			public
			static
			void
			Отменить_Все()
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
							millisecondsDelay: Миллисекунды,
							cancellationToken: CancellationToken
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
							new
							Action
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

				if (Буфер_Обмена.Содержит_Текст() == false)
				{
					return;
				}




				string
				Текст_В_Буфере_Обмена =
				Буфер_Обмена.Получить_Текст();




				if (Текст_В_Буфере_Обмена == Текст)
				{
					Буфер_Обмена.Очистить();

					Уведомление.Отобразить();
				}
			}




			/// <summary>
			/// Уведомление
			/// </summary>
			private
			static
			class
			Уведомление
			{
				/// <remarks>
				/// Метод должен быть вызван главным потоком
				/// </remarks>
				public
				static
				void
				Отобразить()
				{
					var
					NotifyIcon =
					new
					NotifyIcon();




					NotifyIcon.Text = "Safe";

					NotifyIcon.Icon = Properties.Resources.Иконка_Приложения;

					NotifyIcon.Visible = true;

					NotifyIcon.BalloonTipIcon = ToolTipIcon.Info;

					NotifyIcon.BalloonTipTitle = "Буфер обмена";

					NotifyIcon.BalloonTipText = "Текст удалён из буфера обмена";

					NotifyIcon.Text = "Текст удалён из буфера обмена";

					int
					Миллисекунды =
					15 * 1000;

					NotifyIcon.ShowBalloonTip
					(
						timeout:	Миллисекунды
					);




					Task.Run
					(
						new
						Action
						(
							async
							()
							=>
							await
							Закрыть_NotifyIcon_Спустя_Время_Async
							(
								NotifyIcon,
								Миллисекунды + 500
							)
						)
					);
				}




				private
				static
				async
				Task
				Закрыть_NotifyIcon_Спустя_Время_Async
				(
					NotifyIcon NotifyIcon,
					Int32 Миллисекунды
				)
				{
					try
					{
						if (NotifyIcon == null)
						{
							throw
							new
							ArgumentNullException("NotifyIcon == null");
						}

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
								millisecondsDelay: Миллисекунды
							);
						}
						catch (TaskCanceledException)
						{
							return;
						}




						Закрыть_NotifyIcon_Главным_Потоком(NotifyIcon);
					}
					catch (Exception Исключение)
					{
						Журнал.Исключение(Исключение);
					}
				}




				private
				static
				void
				Закрыть_NotifyIcon_Главным_Потоком(NotifyIcon NotifyIcon)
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
								new
								Action
								(
									()
									=>
									Закрыть_NotifyIcon(NotifyIcon)
								)
							);
						}
						else
						{
							Закрыть_NotifyIcon(NotifyIcon);
						}
					}
				}




				/// <remarks>
				/// Метод должен быть вызван главным потоком
				/// </remarks>
				private
				static
				void
				Закрыть_NotifyIcon(NotifyIcon NotifyIcon)
				{
					NotifyIcon.Dispose();
				}
			}
		}
	}
}
