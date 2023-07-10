using System;
using System.Drawing;
using System.Windows.Forms;




namespace Safe.Формы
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
			Panel_Запись
			{
				public
				Panel_Запись(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					Label_Имя = new Label();

					TextBox_Имя = new TextBox();

					Label_Комментарий = new Label();

					TextBox_Комментарий = new TextBox();

					TabControl_Секреты = new TabControl_Секреты(Id_Записи);




					SuspendLayout();




					Отобразить();




					Dock = DockStyle.Fill;

					SizeChanged += new EventHandler(Panel_SizeChanged);

					Padding =
					new Padding
					(
						left: 5,
						top: 5,
						right: 3,
						bottom: 4
					);




					int
					TabIndex = 0;




					Label_Имя.Text = "Имя Записи:";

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




					Label_Комментарий.Text = "Комментарий Записи:";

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




					TabControl_Секреты.Location =
					new Point
					(
						x: 5,
						y: TextBox_Комментарий.Bottom + 32
					);

					TabControl_Секреты.TabIndex = TabIndex++;




					Controls.Add(Label_Имя);

					Controls.Add(TextBox_Имя);

					Controls.Add(Label_Комментарий);

					Controls.Add(TextBox_Комментарий);

					Controls.Add(TabControl_Секреты);




					ResumeLayout();
				}
			}
		}
	}
}
