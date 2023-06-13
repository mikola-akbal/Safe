using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная : Form
	{
		public
		Form_Главная()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}




		private
		void
		Form_Главная_Load(object sender, EventArgs e)
		{
			TreeView_Папки_И_Записи.Отобразить(Секреты.Данные.Изменяемые);
		}




		private
		void
		Form_Главная_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (Секреты.Данные.Изменены == false &&
				Секреты.Пароль.Изменён == false)
			{
				return;
			}




			var
			Ответ =
			MessageBox.Show
			(
				text: $"Сохранить перед закрытием?",
				caption: "Вопрос",
				buttons: MessageBoxButtons.YesNoCancel,
				icon: MessageBoxIcon.Question
			);




			if (Ответ == DialogResult.Cancel)
			{
				e.Cancel = true;

				return;
			}




			if (Ответ == DialogResult.Yes)
			{
				Хранилище.Сохранить
				(
					Данные: Секреты.Данные.Изменяемые,
					Пароль: Секреты.Пароль.Изменяемый
				);
			}
		}




		private
		void
		Form_Главная_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}
	}
}
