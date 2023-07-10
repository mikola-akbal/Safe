using System;




namespace Safe.Формы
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
			string
			Фильтр =
			TextBox_Фильтр.Text;




			if (Фильтр == null)
			{
				Фильтр =
				String.Empty;
			}




			Form_Главная.Фильтр =
			Фильтр;




			Отобразить();
		}
	}
}
