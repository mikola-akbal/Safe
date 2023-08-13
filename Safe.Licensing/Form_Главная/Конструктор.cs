using Утилиты;




namespace Safe.Licensing
{
	public
	partial
	class
	Form_Главная
	{
		public
		Form_Главная()
		{
			InitializeComponent();




			string
			Путь =
			Настройки.Прочитать_String
			(
				Относительный_Путь: "Path"
			);




			if (Путь != null)
			{
				TextBox_Путь.Text =
				Путь;
			}
		}
	}
}
