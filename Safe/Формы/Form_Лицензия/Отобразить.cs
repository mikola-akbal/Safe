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
			TextBox_Хэш_Компьютера.Text =
			Лицензия.Хэш_Компьютера.В_Строку();
		}
	}
}
