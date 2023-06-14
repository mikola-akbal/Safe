using System;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		private
		void
		TextBox_Фильтр_TextChanged(object sender, EventArgs e)
		{
			TreeView_Папки.Отобразить(Данные.Фильтр(TextBox_Фильтр.Text));
		}
	}
}
