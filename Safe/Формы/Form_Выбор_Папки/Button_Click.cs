namespace Safe.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		private
		void
		Button_Очистить_Фильтр_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			TextBox_Фильтр.Text =
			String.Empty;
		}




		private
		void
		Button_OK_Click(object sender, EventArgs e)
		{
			if (TreeView_Папки.SelectedNode == null)
			{
				return;
			}




			DialogResult =
			DialogResult.OK;
		}




		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			DialogResult =
			DialogResult.Cancel;
		}
	}
}
