namespace
Safe.Формы
{
	public
	partial
	class
	Form_Список_Вхождений
	{
		private
		void
		DataGridView_Список_Вхождений_CellMouseMove
		(
			object sender,
			DataGridViewCellMouseEventArgs DataGridViewCellMouseEventArgs
		)
		{
			int
			Индекс_Строки =
			DataGridViewCellMouseEventArgs.RowIndex;




			if (Индекс_Строки < 0 || Индекс_Строки >= DataGridView_Список_Вхождений.Rows.Count)
			{
				return;
			}




			var
			Строка =
			DataGridView_Список_Вхождений.Rows[Индекс_Строки];




			if (Строка.Selected == false)
			{
				Строка.Selected = true;
			}
		}
	}
}
