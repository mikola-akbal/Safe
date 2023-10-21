namespace
Safe.Формы
{
	public
	partial
	class
	Form_Напоминание
	{
		private
		void
		Form_Напоминание_FormClosing
		(
			object sender,
			FormClosingEventArgs FormClosingEventArgs
		)
		{
			double
			Осталось_Миллисекунд =
			(Конец - DateTime.UtcNow).TotalMilliseconds;




			if (Осталось_Миллисекунд > 0)
			{
				FormClosingEventArgs.Cancel = true;
			}
		}
	}
}
