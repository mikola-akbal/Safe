using Утилиты;




namespace Safe.Licensing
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
					caption:	"Внимание",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Exclamation
				);




				return;
			}




			string
			Пароль =
			TextBox_Пароль.Text;




			if (Пароль.Length == 0)
			{
				MessageBox.Show
				(
					text:		"Укажите пароль",
					caption:	"Внимание",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Exclamation
				);




				return;
			}




			string
			Хэш_В_Виде_Строки =
			TextBox_Хэш.Text;




			if (Хэш_В_Виде_Строки.Length == 0)
			{
				MessageBox.Show
				(
					text:		"Укажите Хэш",
					caption:	"Внимание",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Exclamation
				);




				return;
			}




			if (Хэш_В_Виде_Строки.Содержит_Только_Шестнадцатеричные_Цифры() == false)
			{
				MessageBox.Show
				(
					text:		"Хэш должен содержать только шестнадцатеричные цифры",
					caption:	"Внимание",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Exclamation
				);




				return;
			}




			if (Хэш_В_Виде_Строки.Length % 2 != 0)
			{
				MessageBox.Show
				(
					text:		"Хэш должен содержать чётное количество шестнадцатеричных цифр",
					caption:	"Внимание",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Exclamation
				);




				return;
			}




			byte[]
			RSA_Ключи_В_Зашифрованном_Пакете =
			File.ReadAllBytes(Путь);




			var
			Ключи =
			Криптография.RSA_Ключи_В_Зашифрованном_Пакете.Дешифровать
			(
				RSA_Ключи_В_Зашифрованном_Пакете:		RSA_Ключи_В_Зашифрованном_Пакете,
				Пароль:									Пароль
			);




			byte[]
			Хэш =
			Массив_Байтов.Из_Строки(Хэш_В_Виде_Строки);




			byte[]
			Подпись;




			using (var RSA = new Криптография.RSA(Ключи))
			{
				Подпись =
				RSA.Подписать_Хэш(Хэш);
			}




			var
			SaveFileDialog =
			new SaveFileDialog();




			SaveFileDialog.Title = "Сохранить файл лицензии";




			var
			Результат =
			SaveFileDialog.ShowDialog();




			if (Результат != DialogResult.OK)
			{
				return;
			}




			const
			Int32
			Версия_Файла_Лицензии =
			1;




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
				Файловый_Поток.Записать(Идентификатор.ToByteArray());

				Файловый_Поток.Записать(BitConverter.GetBytes(Версия_Файла_Лицензии));

				Файловый_Поток.Записать(Подпись);
			}
		}
	}
}
