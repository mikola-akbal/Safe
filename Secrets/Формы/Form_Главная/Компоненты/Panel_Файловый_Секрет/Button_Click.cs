using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Утилиты;




namespace Секреты.Формы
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
				private
				void
				Button_Сохранить_На_Диск_Click(object sender, EventArgs e)
				{
					var
					Файловый_Секрет =
					Секреты.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					var
					SaveFileDialog =
					new SaveFileDialog();




					SaveFileDialog.Title = "Сохранение на диск";

					SaveFileDialog.FileName = Типы.Строка.Полная_Копия(Файловый_Секрет.Имя_Файла);




					var
					Результат =
					SaveFileDialog.ShowDialog();




					if (Результат != DialogResult.OK)
					{
						return;
					}




					using
					(
						var
						Файловый_Поток =
						new FileStream
						(
							path:			SaveFileDialog.FileName,
							mode:			FileMode.Create,
							access:			FileAccess.Write,
							share:			FileShare.Read,
							bufferSize:		4096
						)
					)
					{
						Файловый_Поток.Записать(Файловый_Секрет.Тело_Файла);
					}
				}




				private
				void
				Button_Загрузить_С_Диска_Click(object sender, EventArgs e)
				{
					var
					OpenFileDialog =
					new OpenFileDialog();




					OpenFileDialog.Title = "Загрузка с диска";




					var
					Результат =
					OpenFileDialog.ShowDialog();




					if (Результат != DialogResult.OK)
					{
						return;
					}




					var
					Файловый_Секрет =
					Секреты.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Имя_Файла = Типы.Строка.Полная_Копия(Path.GetFileName(OpenFileDialog.FileName));




					using
					(
						var
						Файловый_Поток =
						new FileStream
						(
							path:			OpenFileDialog.FileName,
							mode:			FileMode.Open,
							access:			FileAccess.Read,
							share:			FileShare.Read,
							bufferSize:		4096
						)
					)
					{
						if (Файловый_Поток.Length > Int32.MaxValue)
						{
							throw
							new
							Exception($"Файл слишком большой ({Файл.Представление_Размера(Файловый_Поток.Length)})");
						}




						Int32
						Длина_Файла =
						(Int32)Файловый_Поток.Length;




						Файловый_Секрет.Тело_Файла =
						new byte[Длина_Файла];




						Файловый_Поток.Прочитать(Файловый_Секрет.Тело_Файла);
					}




					Отобразить();
				}




				private
				void
				Button_Удалить_Click(object sender, EventArgs e)
				{
					var
					Ответ =
					MessageBox.Show
					(
						text:		"Удалить файл?",
						caption:	"Подтверждение",
						buttons:	MessageBoxButtons.OKCancel,
						icon:		MessageBoxIcon.Question
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					var
					Файловый_Секрет =
					Секреты.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Имя_Файла = String.Empty;

					Файловый_Секрет.Тело_Файла = new byte[0];




					Отобразить();
				}




				private
				void
				Button_Выбор_Click(object sender, EventArgs e)
				{
					var
					Имена_Файловых_Секретов =
					Секреты.Данные.Изменяемые.Получить_Имена_Файловых_Секретов();




					if (Имена_Файловых_Секретов.Count == 0)
					{
						return;
					}




					var
					Список =
					new List<string>(Имена_Файловых_Секретов);




					Список.Sort();




					var
					Контекстное_Меню =
					new ContextMenuStrip();




					foreach (string Имя in Список)
					{
						var
						Пункт_Меню =
						new ToolStripMenuItem();

						Пункт_Меню.Text = Имя;

						Пункт_Меню.Click += delegate (object sender_2, EventArgs e_2) { TextBox_Имя.Text = Имя; };

						Контекстное_Меню.Items.Add(Пункт_Меню);
					}




					Контекстное_Меню.Font = Font;

					Контекстное_Меню.ShowImageMargin = false;




					Контекстное_Меню.Show
					(
						control:	Button_Выбор,
						position:	new Point
										(
											x: (-1) * Контекстное_Меню.Width + Button_Выбор.Width - 1,
											y: Button_Выбор.Height
										)
					);
				}
			}
		}
	}
}
