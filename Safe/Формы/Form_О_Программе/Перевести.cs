namespace
Safe.Формы
{
	public
	partial
	class
	Form_О_Программе
	{
		public
		void
		Перевести()
		{
			SuspendLayout();

			Text = Перевод.Получить("О программе Safe");
			Button_OK.Text = Перевод.Получить("ОК");

			Отобразить();

			ResumeLayout(false);
			PerformLayout();
		}
	}
}
