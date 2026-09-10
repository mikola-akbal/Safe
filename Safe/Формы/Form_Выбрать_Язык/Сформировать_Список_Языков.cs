namespace
Safe.Формы
{
	public
	partial
	class
	Form_Выбрать_Язык
	{
		private
		void
		Сформировать_Список_Языков()
		{
			ComboBox_Языки.SuspendLayout();

			ComboBox_Языки.Items.Clear();

			ComboBox_Языки.Items.Add(Перевод.Язык.Русский.ToString());
			ComboBox_Языки.Items.Add(Перевод.Язык.Português.ToString());
			ComboBox_Языки.Items.Add(Перевод.Язык.Українська.ToString());
			ComboBox_Языки.Items.Add(Перевод.Язык.English.ToString());

			ComboBox_Языки.ResumeLayout(false);
			ComboBox_Языки.PerformLayout();
		}
	}
}
