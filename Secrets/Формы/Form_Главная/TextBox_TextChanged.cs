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
			Отобразить_Дерево_Данных(База_Данных.Изменяемая.Данные.Фильтр(TextBox_Фильтр.Text));
		}
	}
}
