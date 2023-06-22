using System;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		partial
		class
		Компоненты
		{
			public
			partial
			class
			GroupBox_Значение_Строкового_Секрета
			{
				private
				void
				GroupBox_SizeChanged(object sender, EventArgs e)
				{
					Button_Генерирование_Пароля.Left = Width - Button_Генерирование_Пароля.Width - 5;

					TextBox_Значение.Width = Button_Генерирование_Пароля.Left - TextBox_Значение.Left - 5 + 1;
				}
			}
		}
	}
}
