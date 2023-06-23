using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Строковый_Секрет
			{
				private
				void
				Button_Копировать_Click(object sender, EventArgs e)
				{
					string
					Значение =
					TextBox_Значение.Text;




					if (Значение == null ||
						Значение == String.Empty)
					{
						Clipboard.Clear();

						return;
					}




					Clipboard.SetText(Значение);
				}




				private
				void
				Button_Видимость_Click(object sender, EventArgs e)
				{
					if (TextBox_Значение.PasswordChar == 0)
					{
						TextBox_Значение.PasswordChar = Char_Скрытый_Символ;
					}
					else
					{
						TextBox_Значение.PasswordChar = (Char)0;
					}
				}




				private
				void
				Button_Генерирование_Пароля_Click(object sender, EventArgs e)
				{
					var
					Form_Генерирование_Пароля =
					new Form_Генерирование_Пароля(Id_Строкового_Секрета);




					Form_Генерирование_Пароля.ShowDialog();
				}
			}
		}
	}
}
