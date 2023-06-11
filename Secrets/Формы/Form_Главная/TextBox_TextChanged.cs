using System;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		TextBox_Фильтр_TextChanged(object sender, EventArgs e)
		{
			Отобразить_Данные(Секреты.Данные.Изменяемые.Фильтр(TextBox_Фильтр.Text));
		}
	}
}
