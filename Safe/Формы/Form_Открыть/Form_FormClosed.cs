using System.Windows.Forms;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Открыть
	{
		private
		void
		Form_FormClosed(object sender, FormClosedEventArgs e)
		{
			if (Закрыть_Приложение_При_Закрытии_Формы)
			{
				Application.Exit();
			}
		}
	}
}
