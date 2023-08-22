using Криптография;
using Утилиты;




namespace
Safe.Licensing
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		Подписать()
		{
			string
			Путь =
			TextBox_Путь.Text;




			if (File.Exists(Путь) == false)
			{
				MessageBox.Show
				(
					text:		$"Файл \"{Путь}\" не существует!",
					caption:	"Ошибка",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);




				return;
			}




			string
			Пароль =
			TextBox_Пароль.Text;




			string
			Хэш_Компьютера_В_Виде_Строки =
			TextBox_Хэш_Компьютера.Text;




			if (Хэш_Компьютера_В_Виде_Строки.Length == 0)
			{
				MessageBox.Show
				(
					text:		"Укажите Хэш компьютера",
					caption:	"Ошибка",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);




				return;
			}




			if (Хэш_Компьютера_В_Виде_Строки.Содержит_Только_Шестнадцатеричные_Цифры() == false)
			{
				MessageBox.Show
				(
					text:		"Хэш компьютера должен содержать только шестнадцатеричные цифры",
					caption:	"Ошибка",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);




				return;
			}




			if (Хэш_Компьютера_В_Виде_Строки.Length % 2 != 0)
			{
				MessageBox.Show
				(
					text:		"Хэш компьютера должен содержать чётное количество шестнадцатеричных цифр",
					caption:	"Ошибка",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);




				return;
			}




			byte[]
			Хэш_Компьютера =
			Массив_Байтов.Из_Строки(Хэш_Компьютера_В_Виде_Строки);




			if (Хэш_Компьютера.Length != Криптография.SHA256.Длина)
			{
				MessageBox.Show
				(
					text:		$"Хэш компьютера должен быть хэшем SHA256 (длина {Криптография.SHA256.Длина} байта), а указан хэш с длиной {Хэш_Компьютера.Length}",
					caption:	"Ошибка",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);




				return;
			}




			var
			Сертификат =
			new
			Сертификат();




			Сертификат.Атрибуты.Добавить
			(
				new
				Сертификат.Атрибут()
				{
					Имя = "ComputerHash",
					Значение = Хэш_Компьютера
				}
			);




			byte[]
			RSA_Ключи_В_Зашифрованном_Пакете =
			File.ReadAllBytes(Путь);




			var
			RSA_Ключи =
			Криптография.RSA_Ключи_В_Зашифрованном_Пакете.Дешифровать
			(
				RSA_Ключи_В_Зашифрованном_Пакете,
				Пароль
			);




			Сертификат.Подписать(RSA_Ключи);




			byte[]
			Сертификат_В_Виде_Массива_Байтов =
			Сертификат.В_Массив_Байтов();




			var
			SaveFileDialog =
			new
			SaveFileDialog();




			SaveFileDialog.Title = "Сохранить файл лицензии";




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
				new
				FileStream
				(
					path:			SaveFileDialog.FileName,
					mode:			FileMode.Create,
					access:			FileAccess.Write,
					share:			FileShare.Read,
					bufferSize:		4096
				)
			)
			{
				Файловый_Поток.Записать(Сертификат_В_Виде_Массива_Байтов);
			}
		}
	}
}
