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
		Form_FormClosing(object sender, FormClosingEventArgs FormClosingEventArgs)
		{
			if (Секреты.Данные.Изменены == false &&
				Секреты.Пароль.Изменён  == false)
			{
				Единственный_Экземпляр = null;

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
				FormClosingEventArgs.Cancel = true;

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




			Единственный_Экземпляр = null;
		}
	}
}
