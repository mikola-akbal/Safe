namespace
Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		void
		Перевести()
		{
			SuspendLayout();

			Text = Перевод.Получить("Safe");

			ResumeLayout(false);
			PerformLayout();
		}
	}
}
