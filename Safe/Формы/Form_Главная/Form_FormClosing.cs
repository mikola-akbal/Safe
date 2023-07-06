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
			Form_Сообщение.Показать
			(
				Текст:				"Сохранить перед закрытием?",
				Заголовок:			"Вопрос",
				Кнопки:				Кнопки.Да_Нет_Отмена,
				Первая_Иконка:		Properties.Resources.Сохранить_58,
				Вторая_Иконка:		Properties.Resources.Вопрос_58
			);




			if (Ответ == DialogResult.Cancel)
			{
				FormClosingEventArgs.Cancel = true;

				return;
			}




			if (Ответ == DialogResult.Yes)
			{
				Файл.Сохранить
				(
					Данные:		Сейф.Данные.Изменяемые,
					Пароль:		Сейф.Пароль.Изменяемый
				);
			}




			Единственный_Экземпляр = null;
		}
	}
}
