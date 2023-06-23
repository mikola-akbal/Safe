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
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			TabPage_Основное
			{
				public
				TabPage_Основное(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					Label_Имя = new Label();

					TextBox_Имя = new TextBox();

					Label_Комментарий = new Label();

					TextBox_Комментарий = new TextBox();




					SuspendLayout();




					Отобразить();




					Text = "Основное";

					BackColor = SystemColors.Control;

					SizeChanged += new EventHandler(TabPage_SizeChanged);




					int
					TabIndex = 0;




					Label_Имя.Text = "Имя записи:";

					Label_Имя.Location =
					new Point
					(
						x: 5,
						y: 8
					);

					Label_Имя.AutoSize = true;

					Label_Имя.TabIndex = TabIndex++;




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

					TextBox_Имя.TabIndex = TabIndex++;




					Label_Комментарий.Text = "Комментарий записи:";

					Label_Комментарий.Location =
					new Point
					(
						x: 5,
						y: TextBox_Имя.Bottom + 32
					);

					Label_Комментарий.AutoSize = true;

					Label_Комментарий.TabIndex = TabIndex++;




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

					TextBox_Комментарий.TabIndex = TabIndex++;




					Controls.Add(Label_Имя);

					Controls.Add(TextBox_Имя);

					Controls.Add(Label_Комментарий);

					Controls.Add(TextBox_Комментарий);




					ResumeLayout(false);
				}
			}
		}
	}
}
