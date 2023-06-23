using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Генерирование_Пароля
	{
		private
		void
		TextBox_Длина_KeyPress(object sender, KeyPressEventArgs KeyPressEventArgs)
		{
			// Разрешаем ввод цифр
			if (KeyPressEventArgs.KeyChar >= '0' &&
				KeyPressEventArgs.KeyChar <= '9')
			{
				return;
			}




			// BackSpace
			if (KeyPressEventArgs.KeyChar == 8)
			{
				return;
			}




			// Другие символы в этом поле вводить нельзя
			KeyPressEventArgs.Handled = true;
		}
	}
}
