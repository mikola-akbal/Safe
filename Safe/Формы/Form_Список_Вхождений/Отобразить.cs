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
			Высота_Строки = 32;




			foreach (var Вхождение in Список_Вхождений)
			{
				var
				Строка =
				DataGridView_Список_Вхождений.Rows[DataGridView_Список_Вхождений.Rows.Add()];

				Строка.Height = Высота_Строки;

				Строка.DefaultCellStyle.ForeColor = Color.Navy;

				Строка.Cells[0].Value = Вхождение.Строка;

				Строка.Cells[1].Value = Вхождение.Количество;

				Строка.Cells[2].Value = Вхождение.Частота;
			}




			DataGridView_Список_Вхождений.ResumeLayout();
		}
	}
}
