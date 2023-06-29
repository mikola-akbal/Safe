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
		Файл_Сохранить()
		{
			if (Сейф.Данные.Изменены == false &&
				Сейф.Пароль.Изменён  == false)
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




			Файл.Сохранить
			(
				Данные:		Сейф.Данные.Изменяемые,
				Пароль:		Сейф.Пароль.Изменяемый
			);




			Сейф.Данные.Неизменённые =
			Сейф.Данные.Изменяемые.Полная_Копия();




			Сейф.Пароль.Неизменённый =
			Сейф.Пароль.Изменяемый.Полная_Копия();
		}
	}
}
