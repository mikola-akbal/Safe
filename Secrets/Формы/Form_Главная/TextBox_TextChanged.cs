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
			База_Данных.Отображаемая.Применить_Фильтр(TextBox_Фильтр.Text);

			Отобразить_Дерево_Папок_И_Записей();
		}
	}
}
