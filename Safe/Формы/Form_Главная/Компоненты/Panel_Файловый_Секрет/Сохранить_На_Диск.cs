using System;
using System.IO;
using System.Windows.Forms;
using Утилиты;




namespace Сейф.Формы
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
				Сохранить_На_Диск()
				{
					var
					Файловый_Секрет =
					Сейф.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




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

					SaveFileDialog.FileName = Файловый_Секрет.Имя_Файла.Полная_Копия();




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
			}
		}
	}
}
