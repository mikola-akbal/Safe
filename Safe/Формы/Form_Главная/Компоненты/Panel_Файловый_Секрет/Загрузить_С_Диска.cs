using System;
using System.IO;
using System.Windows.Forms;
using Утилиты;




namespace Safe.Формы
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
				Загрузить_С_Диска()
				{
					var
					OpenFileDialog =
					new OpenFileDialog();




					OpenFileDialog.Title = "Загрузить с диска";




					var
					Результат =
					OpenFileDialog.ShowDialog();




					if (Результат != DialogResult.OK)
					{
						return;
					}




					var
					Файловый_Секрет =
					Safe.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Имя_Файла = Path.GetFileName(OpenFileDialog.FileName).Полная_Копия();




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
			}
		}
	}
}
