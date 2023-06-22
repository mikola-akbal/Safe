using System;
using System.Drawing;
using System.Windows.Forms;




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
				public
				GroupBox_Значение_Строкового_Секрета(Guid Id_Строкового_Секрета)
				{
					this.Id_Строкового_Секрета = Id_Строкового_Секрета;




					Button_Копировать = new Button();

					Button_Генерирование_Пароля = new Button();

					TextBox_Значение = new TextBox();

					Button_Видимость = new Button();




					SuspendLayout();




					Отобразить();




					Text = "Значение строкового секрета";

					SizeChanged += new EventHandler(GroupBox_SizeChanged);




					Button_Копировать.Text = String.Empty;

					Button_Копировать.Location =
					new Point
					(
						x: 5,
						y: 19
					);

					Button_Копировать.Size =
					new Size
					(
						width: 26,
						height: 26
					);

					Button_Копировать.Image = Properties.Resources.Копировать_16;

					Button_Копировать.Click += new EventHandler(Button_Копировать_Click);




					Button_Генерирование_Пароля.Text = String.Empty;

					Button_Генерирование_Пароля.Top = Button_Копировать.Top;

					Button_Генерирование_Пароля.Size =
					new Size
					(
						width: 26,
						height: 26
					);

					Button_Генерирование_Пароля.Click += new EventHandler(Button_Генерирование_Пароля_Click);




					TextBox_Значение.Location =
					new Point
					(
						x: Button_Копировать.Right + 5 - 1,
						y: Button_Копировать.Top + 1
					);

					TextBox_Значение.Multiline = true;

					TextBox_Значение.Height = 92;

					TextBox_Значение.ScrollBars = ScrollBars.Both;

					TextBox_Значение.TextChanged += new EventHandler(TextBox_Значение_TextChanged);

					TextBox_Значение.PasswordChar = Char_Скрытый_Символ;

					TextBox_Значение.TabIndex = 3;




					Height = TextBox_Значение.Bottom + 10;




					Button_Видимость.Text = String.Empty;

					Button_Видимость.Size =
					new Size
					(
						width: 26,
						height: 26
					);

					Button_Видимость.Location =
					new Point
					(
						x: Button_Копировать.Left,
						y: TextBox_Значение.Bottom - Button_Видимость.Height + 1
					);

					Button_Видимость.Image = Properties.Resources.Глаз_16;

					Button_Видимость.Click += new EventHandler(Button_Видимость_Click);




					Controls.Add(Button_Копировать);

					Controls.Add(Button_Генерирование_Пароля);

					Controls.Add(TextBox_Значение);

					Controls.Add(Button_Видимость);




					ResumeLayout(false);
				}
			}
		}
	}
}
