using Утилиты;




namespace
Safe.Licensing
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		Form_Главная_FormClosed(object sender, FormClosedEventArgs e)
		{
			Настройки.Сохранить_String
			(
				Относительный_Путь:		"Path",
				Значение:				TextBox_Путь.Text
			);
		}
	}
}
