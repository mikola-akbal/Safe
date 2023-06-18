using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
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
	}
}
