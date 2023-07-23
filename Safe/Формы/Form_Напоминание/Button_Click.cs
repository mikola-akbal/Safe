namespace Safe.Формы
{
	public
	partial
	class
	Form_Напоминание
	{
		private
		void
		Button_Лицензия_Click(object sender, EventArgs e)
		{
			var
			Form_Лицензия =
			new Form_Лицензия();




			Form_Лицензия.ShowDialog();
		}




		private
		void
		Button_OK_Click(object sender, EventArgs e)
		{
			Close();
		}
	}
}
