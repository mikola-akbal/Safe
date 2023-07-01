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
		Отменить_Изменения()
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
				text:		$"Отменить изменения?",
				caption:	"Подтверждение",
				buttons:	MessageBoxButtons.OKCancel,
				icon:		MessageBoxIcon.Question
			);




			if (Ответ != DialogResult.OK)
			{
				return;
			}




			Сейф.Данные.Изменяемые =
			Сейф.Данные.Неизменённые.Полная_Копия();




			Сейф.Пароль.Изменяемый =
			Сейф.Пароль.Неизменённый.Полная_Копия();




			Отобразить();
		}
	}
}
