using System;
using System.Windows.Forms;
using Сейф.Формы;




namespace Сейф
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
		static
		void
		Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);




			Миграция_4_В_5.Выполнить();




			if (Файл.Существует == false)
			{
				var
				Ответ =
				MessageBox.Show
				(
					text:		"Файл сейфа не обнаружен. Создать пустой файл сейфа с пустым паролем?",
					caption:	"Вопрос",
					buttons:	MessageBoxButtons.OKCancel,
					icon:		MessageBoxIcon.Question
				);




				if (Ответ != DialogResult.OK)
				{
					return;
				}




				Файл.Создать();
			}




			var
			Form_Открыть =
			new Form_Открыть();




			Form_Открыть.Show();




			Application.Run();
		}
	}
}
