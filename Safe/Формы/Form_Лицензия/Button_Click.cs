using System.Diagnostics;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Лицензия
	{
		private
		void
		Button_Хэш_Компьютера_Скопировать_Click(object sender, EventArgs e)
		{
			string
			Хэш_Компьютера =
			TextBox_Хэш_Компьютера.Text;




			if (Хэш_Компьютера == null ||
				Хэш_Компьютера == String.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Хэш_Компьютера);
		}




		private
		void
		Button_Mailto_Скопировать_Click(object sender, EventArgs e)
		{
			if (Mailto == null ||
				Mailto == String.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Mailto);
		}




		private
		void
		Button_Mailto_Отправить_Письмо_Click(object sender, EventArgs e)
		{
			Process.Start(new ProcessStartInfo(Mailto) { UseShellExecute = true });
		}
	}
}
