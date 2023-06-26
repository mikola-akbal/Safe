using System.Windows.Forms;




namespace Сейф.Формы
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
			if (Сейф.Данные.Изменены == false &&
				Сейф.Пароль.Изменён  == false)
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
					Данные: Сейф.Данные.Изменяемые,
					Пароль: Сейф.Пароль.Изменяемый
				);
			}




			Единственный_Экземпляр = null;
		}
	}
}
