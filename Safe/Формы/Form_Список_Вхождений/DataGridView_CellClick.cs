namespace Safe.Формы
{
	public
	partial
	class
	Form_Список_Вхождений
	{
		private
		void
		DataGridView_Список_Вхождений_CellClick
		(
			object sender,
			DataGridViewCellEventArgs DataGridViewCellEventArgs
		)
		{
			int
			Индекс_Строки =
			DataGridViewCellEventArgs.RowIndex;




			if (Индекс_Строки < 0 || Индекс_Строки >= DataGridView_Список_Вхождений.Rows.Count)
			{
				return;
			}




			var
			Строка =
			DataGridView_Список_Вхождений.Rows[Индекс_Строки];




			if (Строка == null)
			{
				throw
				new
				Exception("Строка == null");
			}




			var
			Tag =
			Строка.Tag;




			if (Tag == null)
			{
				throw
				new
				Exception("Tag == null");
			}

			if ((Tag is Вхождение) == false)
			{
				throw
				new
				Exception($"(Tag is Вхождение) == false. Тип Tag = {Tag.GetType().FullName}.");
			}




			var
			Вхождение =
			Tag as Вхождение;




			Обработчик_Выбора_(Вхождение.Строка);




			Close();
		}
	}
}
