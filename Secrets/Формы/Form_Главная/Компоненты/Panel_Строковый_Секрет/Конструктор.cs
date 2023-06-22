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
			Panel_Строковый_Секрет
			{
				public
				Panel_Строковый_Секрет(Guid Id_Строкового_Секрета)
				{
					this.Id_Строкового_Секрета = Id_Строкового_Секрета;




					Label_Имя = new Label();

					TextBox_Имя = new TextBox();

					GroupBox_Значение_Строкового_Секрета = new GroupBox_Значение_Строкового_Секрета(Id_Строкового_Секрета);

					Label_Комментарий = new Label();

					TextBox_Комментарий = new TextBox();




					SuspendLayout();




					Отобразить();




					Dock = DockStyle.Fill;

					SizeChanged += new EventHandler(Panel_SizeChanged);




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

					TextBox_Имя.Height = 24;

					TextBox_Имя.TextAlign = HorizontalAlignment.Center;

					TextBox_Имя.TextChanged += new EventHandler(TextBox_Имя_TextChanged);

					TextBox_Имя.TabIndex = 1;




					GroupBox_Значение_Строкового_Секрета.Location =
					new Point
					(
						x: 5,
						y: TextBox_Имя.Bottom + 21
					);

					GroupBox_Значение_Строкового_Секрета.TabIndex = 2;




					Label_Комментарий.Text = "Комментарий строкового секрета:";

					Label_Комментарий.Location =
					new Point
					(
						x: 5,
						y: GroupBox_Значение_Строкового_Секрета.Bottom + 16
					);

					Label_Комментарий.AutoSize = true;

					Label_Комментарий.TabIndex = 3;




					TextBox_Комментарий.Location =
					new Point
					(
						x: 5,
						y: Label_Комментарий.Bottom - 3
					);

					TextBox_Комментарий.Multiline = true;

					TextBox_Комментарий.Height = 92;

					TextBox_Комментарий.ScrollBars = ScrollBars.Both;

					TextBox_Комментарий.TextChanged += new EventHandler(TextBox_Комментарий_TextChanged);

					TextBox_Комментарий.TabIndex = 4;




					Controls.Add(Label_Имя);

					Controls.Add(TextBox_Имя);

					Controls.Add(GroupBox_Значение_Строкового_Секрета);

					Controls.Add(Label_Комментарий);

					Controls.Add(TextBox_Комментарий);




					ResumeLayout(false);
				}
			}
		}
	}
}
