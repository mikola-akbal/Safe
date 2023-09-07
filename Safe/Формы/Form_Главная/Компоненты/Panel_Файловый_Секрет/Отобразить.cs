namespace
Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Файловый_Секрет
			{
				public
				void
				Отобразить()
				{
					var
					Файловый_Секрет =
					Safe.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					bool
					Файловый_Секрет_Соответствует_Фильтру =
					Файловый_Секрет.Соответствует_Фильтру(Form_Главная.Фильтр);




					if (Файловый_Секрет_Соответствует_Фильтру == false)
					{
						// Panel_Файловый_Секрет ещё не добавлена в форму
						// Этот вызов Отобразить() производится конструктором

						if (Parent == null)
						{
							return;
						}




						if ((Parent is SplitterPanel) == false)
						{
							throw
							new
							Exception($"Родителем Panel_Файловый_Секрет должна быть SplitterPanel. Тип = {Parent.GetType().FullName}.");
						}




						var
						SplitterPanel =
						Parent as SplitterPanel;




						SplitterPanel.SuspendLayout();

						SplitterPanel.Controls.Clear();

						SplitterPanel.ResumeLayout();




						return;
					}




					Отображение = true;




					SuspendLayout();



					if (TextBox_Имя.Text != Файловый_Секрет.Имя)
					{
						TextBox_Имя.Text = Файловый_Секрет.Имя.Полная_Копия();
					}




					if (TextBox_Имя_Файла.Text != Файловый_Секрет.Имя_Файла)
					{
						TextBox_Имя_Файла.Text = Файловый_Секрет.Имя_Файла.Полная_Копия();
					}




					string
					Представление_Размера =
					Файл.Представление_Размера(Файловый_Секрет.Тело_Файла.LongLength);




					if (TextBox_Длина_Тела.Text != Представление_Размера)
					{
						TextBox_Длина_Тела.Text = Представление_Размера;
					}




					if (TextBox_Комментарий.Text != Файловый_Секрет.Комментарий)
					{
						TextBox_Комментарий.Text = Файловый_Секрет.Комментарий.Полная_Копия();
					}




					ResumeLayout();




					Отображение = false;
				}




				/// <summary>
				/// Флаг, показывающий, что изменения производятся функцией Отобразить()
				/// </summary>
				private
				bool
				Отображение = false;
			}
		}
	}
}
