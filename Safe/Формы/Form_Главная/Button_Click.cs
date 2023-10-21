namespace
Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		Button_Очистить_Фильтр_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			TextBox_Фильтр.Text =
			String.Empty;
		}
	}
}
