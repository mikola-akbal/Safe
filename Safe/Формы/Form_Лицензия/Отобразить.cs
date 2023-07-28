using Утилиты;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Лицензия
	{
		private
		void
		Отобразить()
		{
			TextBox_Условия.Text =
			Условия;




			TextBox_Хэш_Компьютера.Text =
			Лицензия.Хэш_Компьютера.В_Строку();




			TextBox_Mailto.Text =
			Mailto;




			LinkLabel_Mailto.Links.Add
			(
				new LinkLabel.Link(
			);
		}
	}
}
