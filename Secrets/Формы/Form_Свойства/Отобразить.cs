using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Свойства
	{
		private
		void
		Отобразить()
		{
			int
			Размер_Файла_Хранилища =
			Хранилище.Размер();




			TextBox_Размер_Файла_Хранилища.Text = Размер_Файла_Хранилища.ToString();
		}
	}
}
