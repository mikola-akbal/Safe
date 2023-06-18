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
				public
				Panel_Запись(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					TabControl_Главный = new TabControl();

					TabPage_Основное = new TabPage();

					TabPage_Строковые_Секреты = new TabPage();

					TabPage_Файловые_Секреты = new TabPage();

					Label_Запись_Имя = new Label();

					TextBox_Запись_Имя = new TextBox();

					Label_Запись_Комментарий = new Label();

					TextBox_Запись_Комментарий = new TextBox();




					SuspendLayout();




					Отобразить();




					Dock = DockStyle.Fill;

					Name = "Panel_Запись";

					Padding =
					new Padding
					(
						left: 5,
						top: 5,
						right: 3,
						bottom: 4
					);

					TabIndex = 0;




					TabControl_Главный.Name = "TabControl_Главный";

					TabControl_Главный.Dock = DockStyle.Fill;

					TabControl_Главный.SelectedIndex = Выбранная_Закладка;

					TabControl_Главный.SelectedIndexChanged += new EventHandler(TabControl_Главный_SelectedIndexChanged);

					TabControl_Главный.TabIndex = 0;




					TabPage_Основное.Name = "TabPage_Основное";

					TabPage_Основное.Text = "Основное";

					TabPage_Основное.BackColor = SystemColors.Control;

					TabPage_Основное.SizeChanged += new EventHandler(TabPage_Основное_SizeChanged);

					TabPage_Основное.TabIndex = 0;




					TabPage_Строковые_Секреты.Name = "TabPage_Строковые_Секреты";

					TabPage_Строковые_Секреты.Text = "Строковые секреты";

					TabPage_Строковые_Секреты.BackColor = SystemColors.Control;

					TabPage_Строковые_Секреты.TabIndex = 1;




					TabPage_Файловые_Секреты.Name = "TabPage_Файловые_Секреты";

					TabPage_Файловые_Секреты.Text = "Файловые секреты";

					TabPage_Файловые_Секреты.BackColor = SystemColors.Control;

					TabPage_Файловые_Секреты.TabIndex = 2;




					Label_Запись_Имя.Name = "Label_Запись_Имя";

					Label_Запись_Имя.Text = "Имя записи:";

					Label_Запись_Имя.Location =
					new Point
					(
						x: 5,
						y: 8
					);

					Label_Запись_Имя.AutoSize = true;

					Label_Запись_Имя.TabIndex = 0;




					TextBox_Запись_Имя.Location =
					new Point
					(
						x: 5,
						y: Label_Запись_Имя.Bottom - 3
					);

					TextBox_Запись_Имя.Name = "TextBox_Запись_Имя";

					TextBox_Запись_Имя.Size =
					new Size
					(
						width: 100,
						height: 24
					);

					TextBox_Запись_Имя.TextAlign = HorizontalAlignment.Center;

					TextBox_Запись_Имя.TextChanged += new EventHandler(TextBox_Запись_Имя_TextChanged);

					TextBox_Запись_Имя.TabIndex = 1;




					Label_Запись_Комментарий.Name = "Label_Запись_Комментарий";

					Label_Запись_Комментарий.Text = "Комментарий:";

					Label_Запись_Комментарий.Location =
					new Point
					(
						x: 5,
						y: TextBox_Запись_Имя.Bottom + 16
					);

					Label_Запись_Комментарий.AutoSize = true;

					Label_Запись_Комментарий.TabIndex = 2;




					TextBox_Запись_Комментарий.Location =
					new Point
					(
						x: 5,
						y: Label_Запись_Комментарий.Bottom - 3
					);

					TextBox_Запись_Комментарий.Name = "TextBox_Запись_Комментарий";

					TextBox_Запись_Комментарий.Multiline = true;

					TextBox_Запись_Комментарий.Size =
					new Size
					(
						width: 100,
						height: 92
					);

					TextBox_Запись_Комментарий.ScrollBars = ScrollBars.Both;

					TextBox_Запись_Комментарий.TextChanged += new EventHandler(TextBox_Запись_Комментарий_TextChanged);

					TextBox_Запись_Комментарий.TabIndex = 3;




					Controls.Add(TabControl_Главный);

					TabControl_Главный.Controls.Add(TabPage_Основное);

					TabControl_Главный.Controls.Add(TabPage_Строковые_Секреты);

					TabControl_Главный.Controls.Add(TabPage_Файловые_Секреты);

					TabPage_Основное.Controls.Add(Label_Запись_Имя);

					TabPage_Основное.Controls.Add(TextBox_Запись_Имя);

					TabPage_Основное.Controls.Add(Label_Запись_Комментарий);

					TabPage_Основное.Controls.Add(TextBox_Запись_Комментарий);




					ResumeLayout(false);
				}
			}
		}
	}
}
