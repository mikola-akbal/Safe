namespace
Safe.Формы
{
	public
	partial
	class
	Form_Свойства
	{
		public
		void
		Перевести()
		{
			SuspendLayout();

			Text = Перевод.Получить("Свойства");
			Button_OK.Text = Перевод.Получить("OK");
			DataGridView_Свойства.Columns[0].HeaderText = Перевод.Получить("Метрика");
			DataGridView_Свойства.Columns[1].HeaderText = Перевод.Получить("Значение");

			Отобразить();

			ResumeLayout(false);
			PerformLayout();
		}
	}
}
