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
		Button_Путь_Выбрать_Click(object sender, EventArgs e)
		{
			var
			OpenFileDialog =
			new
			OpenFileDialog();




			OpenFileDialog.Title = "Выбрать";




			var
			Результат =
			OpenFileDialog.ShowDialog();




			if (Результат != DialogResult.OK)
			{
				return;
			}




			TextBox_Путь.Text =
			OpenFileDialog.FileName;
		}




		private
		void
		Button_Хэш_Компьютера_Вставить_Click(object sender, EventArgs e)
		{
			if (Clipboard.ContainsText())
			{
				string
				Текст =
				Clipboard.GetText(format: TextDataFormat.UnicodeText);




				TextBox_Хэш_Компьютера.Text = Текст;
			}
		}




		private
		void
		Button_Подписать_Click(object sender, EventArgs e)
		{
			Подписать();
		}
	}
}
