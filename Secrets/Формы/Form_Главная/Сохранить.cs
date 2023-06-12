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
		Сохранить()
		{
			if (Секреты.Данные.Изменены == false &&
				Секреты.Пароль.Изменён  == false)
			{
				return;
			}




			var
			Ответ =
			MessageBox.Show
			(
				text:		$"Сохранить?",
				caption:	"Подтверждение",
				buttons:	MessageBoxButtons.OKCancel,
				icon:		MessageBoxIcon.Question
			);




			if (Ответ != DialogResult.OK)
			{
				return;
			}




			Хранилище.Сохранить
			(
				Данные: Секреты.Данные.Изменяемые,
				Пароль: Секреты.Пароль.Изменяемый
			);




			Секреты.Данные.Неизменённые =
			Секреты.Данные.Изменяемые.Полная_Копия();




			Секреты.Пароль.Неизменённый =
			Типы.Строка.Полная_Копия(Секреты.Пароль.Изменяемый);
		}
	}
}
