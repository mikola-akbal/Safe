namespace
Safe.Формы
{
	public
	partial
	class
	Form_Свойства
	{
		private
		void
		Form_Свойства_FormClosing(object sender, FormClosingEventArgs e)
		{
			Form_Напоминание.Напоминание(this);
		}
	}
}
