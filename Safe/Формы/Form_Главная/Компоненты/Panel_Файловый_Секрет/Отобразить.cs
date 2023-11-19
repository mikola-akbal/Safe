using Формы;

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
					Workset.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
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




					if (Label_Длина.Text != Представление_Размера)
					{
						Label_Длина.Text = Представление_Размера;

						Label_Длина.Установить_Размер_На_Основе_Текста_И_Шрифта();
					}




					if (TextBox_Комментарий.Text != Файловый_Секрет.Комментарий)
					{
						TextBox_Комментарий.Text = Файловый_Секрет.Комментарий.Полная_Копия();
					}




					if (Workset.Файловый_Секрет.Имя_Изменено(Id_Файлового_Секрета))
					{
						if (TextBox_Имя.ForeColor != Цвета.TextBox.Изменённый.Текст)
						{
							TextBox_Имя.ForeColor = Цвета.TextBox.Изменённый.Текст;
						}

						if (TextBox_Имя.BackColor != Цвета.TextBox.Изменённый.Фон)
						{
							TextBox_Имя.BackColor = Цвета.TextBox.Изменённый.Фон;
						}
					}
					// Имя не изменено
					else
					{
						if (TextBox_Имя.ForeColor != Цвета.TextBox.Неизменённый.Текст)
						{
							TextBox_Имя.ForeColor = Цвета.TextBox.Неизменённый.Текст;
						}

						if (TextBox_Имя.BackColor != Цвета.TextBox.Неизменённый.Фон)
						{
							TextBox_Имя.BackColor = Цвета.TextBox.Неизменённый.Фон;
						}
					}




					if (Workset.Файловый_Секрет.Имя_Файла_Изменено(Id_Файлового_Секрета))
					{
						if (TextBox_Имя_Файла.ForeColor != Цвета.TextBox.Изменённый.Текст)
						{
							TextBox_Имя_Файла.ForeColor = Цвета.TextBox.Изменённый.Текст;
						}

						if (TextBox_Имя_Файла.BackColor != Цвета.TextBox.Изменённый.Фон)
						{
							TextBox_Имя_Файла.BackColor = Цвета.TextBox.Изменённый.Фон;
						}
					}
					// Имя Файла не изменено
					else
					{
						if (TextBox_Имя_Файла.ForeColor != Цвета.TextBox.Неизменённый.Текст)
						{
							TextBox_Имя_Файла.ForeColor = Цвета.TextBox.Неизменённый.Текст;
						}

						if (TextBox_Имя_Файла.BackColor != Цвета.TextBox.Неизменённый.Фон)
						{
							TextBox_Имя_Файла.BackColor = Цвета.TextBox.Неизменённый.Фон;
						}
					}




					if (Workset.Файловый_Секрет.Тело_Файла_Изменено(Id_Файлового_Секрета))
					{
						if (Label_Тело_Файла.ForeColor != Цвета.Label.Изменённый.Текст)
						{
							Label_Тело_Файла.ForeColor = Цвета.Label.Изменённый.Текст;
						}

						if (Label_Тело_Файла.BackColor != Цвета.Label.Изменённый.Фон)
						{
							Label_Тело_Файла.BackColor = Цвета.Label.Изменённый.Фон;
						}
					}
					// Тело Файла не изменено
					else
					{
						if (Label_Тело_Файла.ForeColor != Цвета.Label.Неизменённый.Текст)
						{
							Label_Тело_Файла.ForeColor = Цвета.Label.Неизменённый.Текст;
						}

						if (Label_Тело_Файла.BackColor != Цвета.Label.Неизменённый.Фон)
						{
							Label_Тело_Файла.BackColor = Цвета.Label.Неизменённый.Фон;
						}
					}




					if (Workset.Файловый_Секрет.Длина_Тела_Файла_Изменена(Id_Файлового_Секрета))
					{
						if (Label_Длина.ForeColor != Цвета.Label.Изменённый.Текст)
						{
							Label_Длина.ForeColor = Цвета.Label.Изменённый.Текст;
						}

						if (Label_Длина.BackColor != Цвета.Label.Изменённый.Фон)
						{
							Label_Длина.BackColor = Цвета.Label.Изменённый.Фон;
						}
					}
					// Длина Тела Файла не изменена
					else
					{
						if (Label_Длина.ForeColor != Цвета.Label.Неизменённый.Текст)
						{
							Label_Длина.ForeColor = Цвета.Label.Неизменённый.Текст;
						}

						if (Label_Длина.BackColor != Цвета.Label.Неизменённый.Фон)
						{
							Label_Длина.BackColor = Цвета.Label.Неизменённый.Фон;
						}
					}




					if (Workset.Файловый_Секрет.Комментарий_Изменён(Id_Файлового_Секрета))
					{
						if (TextBox_Комментарий.ForeColor != Цвета.TextBox.Изменённый.Текст)
						{
							TextBox_Комментарий.ForeColor = Цвета.TextBox.Изменённый.Текст;
						}

						if (TextBox_Комментарий.BackColor != Цвета.TextBox.Изменённый.Фон)
						{
							TextBox_Комментарий.BackColor = Цвета.TextBox.Изменённый.Фон;
						}
					}
					// Комментарий не изменён
					else
					{
						if (TextBox_Комментарий.ForeColor != Цвета.TextBox.Неизменённый.Текст)
						{
							TextBox_Комментарий.ForeColor = Цвета.TextBox.Неизменённый.Текст;
						}

						if (TextBox_Комментарий.BackColor != Цвета.TextBox.Неизменённый.Фон)
						{
							TextBox_Комментарий.BackColor = Цвета.TextBox.Неизменённый.Фон;
						}
					}




					ResumeLayout();

					Отображение = false;
				}




				/// <summary>
				/// Флаг, показывающий, что изменения производятся функцией Отобразить()
				/// </summary>
				private
				bool
				Отображение =
				false;
			}
		}
	}
}
