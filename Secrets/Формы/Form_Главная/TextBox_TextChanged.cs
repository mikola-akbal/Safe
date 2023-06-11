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
			TreeView_Папки_И_Записи.Отобразить(Секреты.Данные.Изменяемые.Фильтр(TextBox_Фильтр.Text));
		}
	}
}
