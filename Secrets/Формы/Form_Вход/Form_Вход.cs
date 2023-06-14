using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Вход : Form
	{
		private
		bool
		Закрыть_Приложение_При_Закрытии_Формы = true;




		public
		Form_Вход()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}




		private void Form_Вход_FormClosed(object sender, FormClosedEventArgs e)
		{
			if (Закрыть_Приложение_При_Закрытии_Формы)
			{
				Application.Exit();
			}
		}
	}
}
