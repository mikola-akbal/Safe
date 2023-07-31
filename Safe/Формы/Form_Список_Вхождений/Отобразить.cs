namespace Safe.Формы
{
	public
	partial
	class
	Form_Список_Вхождений
	{
		private
		void
		Отобразить(List<Вхождение> Список_Вхождений)
		{
			DataGridView_Список_Вхождений.SuspendLayout();




			const
			int
			Высота_Строки = 24;




			foreach (var Вхождение in Список_Вхождений)
			{
				var
				Строка =
				DataGridView_Список_Вхождений.Rows[DataGridView_Список_Вхождений.Rows.Add()];

				Строка.Tag = Вхождение.Строка;

				Строка.Height = Высота_Строки;




				var
				Ячейка =
				Строка.Cells[0];

				Ячейка.Value = Вхождение.Строка;

				Ячейка.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;




				Ячейка =
				Строка.Cells[1];

				Ячейка.Value = Вхождение.Количество;

				Ячейка.Style.Alignment = DataGridViewContentAlignment.MiddleRight;




				Ячейка =
				Строка.Cells[2];

				Ячейка.Value = Вхождение.Частота;

				Ячейка.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
			}




			DataGridView_Список_Вхождений.ResumeLayout();
		}
	}
}
