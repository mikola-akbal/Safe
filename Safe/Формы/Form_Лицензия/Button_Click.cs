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
		Button_Отправить_Письмо_Click(object sender, EventArgs e)
		{
			Process.Start(new ProcessStartInfo(Mailto) { UseShellExecute = true });
		}




		private
		void
		Button_Скопировать_Mailto_Click(object sender, EventArgs e)
		{
			if (Mailto == null ||
				Mailto == String.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Mailto);
		}
	}
}
