using System;
using System.Windows.Forms;
using Секреты.Формы;




namespace Секреты
{
	public
	static
	partial
	class
	Программа
	{
		/// <summary>
		/// Главная точка входа для приложения
		/// </summary>
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);




			if (Хранилище.Существует == false)
			{
				var
				Ответ =
				MessageBox.Show
				(
					text: "Файл хранилища не обнаружен. Создать пустое хранилище с пустым паролем?",
					caption: "Вопрос",
					buttons: MessageBoxButtons.OKCancel,
					icon: MessageBoxIcon.Question
				);




				if (Ответ != DialogResult.OK)
				{
					return;
				}




				Хранилище.Создать();
			}




			var
			Form_Вход =
			new Form_Вход();




			Form_Вход.Show();




			Application.Run();
		}
	}
}
