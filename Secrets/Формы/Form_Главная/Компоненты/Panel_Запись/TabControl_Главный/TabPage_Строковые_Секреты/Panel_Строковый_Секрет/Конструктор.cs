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
			Panel_Запись
			{
				private
				partial
				class
				TabControl_Главный
				{
					public
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						Panel_Строковый_Секрет
						{
							public
							Panel_Строковый_Секрет(Guid Id_Строкового_Секрета)
							{
								this.Id_Строкового_Секрета = Id_Строкового_Секрета;




								Label_Имя = new Label();

								TextBox_Имя = new TextBox();

								Label_Значение = new Label();

								TextBox_Значение = new TextBox();

								Label_Комментарий = new Label();

								TextBox_Комментарий = new TextBox();




								SuspendLayout();




								Отобразить();




								Dock = DockStyle.Fill;

								SizeChanged += new EventHandler(Panel_SizeChanged);

								TabIndex = 0;




								Label_Имя.Text = "Имя строкового секрета:";

								Label_Имя.Location =
								new Point
								(
									x: 5,
									y: 8
								);

								Label_Имя.AutoSize = true;

								Label_Имя.TabIndex = 0;




								TextBox_Имя.Location =
								new Point
								(
									x: 5,
									y: Label_Имя.Bottom - 3
								);

								TextBox_Имя.Size =
								new Size
								(
									width: 100,
									height: 24
								);

								TextBox_Имя.TextAlign = HorizontalAlignment.Center;

								TextBox_Имя.TextChanged += new EventHandler(TextBox_Имя_TextChanged);

								TextBox_Имя.TabIndex = 1;




								Label_Значение.Text = "Значение строкового секрета:";

								Label_Значение.Location =
								new Point
								(
									x: 5,
									y: TextBox_Имя.Bottom + 16
								);

								Label_Значение.AutoSize = true;

								Label_Значение.TabIndex = 2;




								TextBox_Значение.Location =
								new Point
								(
									x: 5,
									y: Label_Значение.Bottom - 3
								);

								TextBox_Значение.Multiline = true;

								TextBox_Значение.Size =
								new Size
								(
									width: 100,
									height: 92
								);

								TextBox_Значение.ScrollBars = ScrollBars.Both;

								TextBox_Значение.TextChanged += new EventHandler(TextBox_Значение_TextChanged);

								TextBox_Значение.TabIndex = 3;




								Label_Комментарий.Text = "Комментарий строкового секрета:";

								Label_Комментарий.Location =
								new Point
								(
									x: 5,
									y: TextBox_Значение.Bottom + 16
								);

								Label_Комментарий.AutoSize = true;

								Label_Комментарий.TabIndex = 4;




								TextBox_Комментарий.Location =
								new Point
								(
									x: 5,
									y: Label_Комментарий.Bottom - 3
								);

								TextBox_Комментарий.Multiline = true;

								TextBox_Комментарий.Size =
								new Size
								(
									width: 100,
									height: 92
								);

								TextBox_Комментарий.ScrollBars = ScrollBars.Both;

								TextBox_Комментарий.TextChanged += new EventHandler(TextBox_Комментарий_TextChanged);

								TextBox_Комментарий.TabIndex = 5;




								Controls.Add(Label_Имя);

								Controls.Add(TextBox_Имя);

								Controls.Add(Label_Значение);

								Controls.Add(TextBox_Значение);

								Controls.Add(Label_Комментарий);

								Controls.Add(TextBox_Комментарий);




								ResumeLayout(false);
							}
						}
					}
				}
			}
		}
	}
}
