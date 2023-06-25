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
			Panel_Файловый_Секрет
			{
				public
				Panel_Файловый_Секрет(Guid Id_Файлового_Секрета)
				{
					this.Id_Файлового_Секрета = Id_Файлового_Секрета;




					Label_Имя = new Label();

					TextBox_Имя = new TextBox();

					Button_Выбор = new Button();

					Label_Имя_Файла = new Label();

					Button_Сохранить = new Button();

					TextBox_Имя_Файла = new TextBox();

					Button_Загрузить = new Button();

					Button_Удалить = new Button();

					Label_Длина_Тела = new Label();

					TextBox_Длина_Тела = new TextBox();

					Label_Комментарий = new Label();

					TextBox_Комментарий = new TextBox();




					SuspendLayout();




					Отобразить();




					Dock = DockStyle.Fill;

					SizeChanged += new EventHandler(Panel_SizeChanged);




					int
					TabIndex = 0;




					Label_Имя.Text = "Имя файлового секрета:";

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

					TextBox_Имя.Height = 24;

					TextBox_Имя.TextAlign = HorizontalAlignment.Center;

					TextBox_Имя.TextChanged += new EventHandler(TextBox_Имя_TextChanged);

					TextBox_Имя.TabIndex = TabIndex++;




					Button_Выбор.Text = String.Empty;

					Button_Выбор.Top = TextBox_Имя.Top - 1;

					Button_Выбор.Size =
					new Size
					(
						width: 26,
						height: 26
					);

					Button_Выбор.Image = Properties.Resources.Треугольник_Вниз_16;

					Button_Выбор.Click += new EventHandler(Button_Выбор_Click);

					Button_Выбор.TabIndex = TabIndex++;




					Label_Имя_Файла.Text = "Имя файла:";

					Label_Имя_Файла.Location =
					new Point
					(
						x: 5,
						y: TextBox_Имя.Bottom + 32
					);

					Label_Имя_Файла.AutoSize = true;

					Label_Имя_Файла.TabIndex = TabIndex++;




					Button_Сохранить.Text = String.Empty;

					Button_Сохранить.Location =
					new Point
					(
						x: 4,
						y: Label_Имя_Файла.Bottom - 4
					);

					Button_Сохранить.Size =
					new Size
					(
						width: 26,
						height: 26
					);

					//Button_Сохранить.Image = Properties.Resources.Копировать_16;

					Button_Сохранить.Click += new EventHandler(Button_Сохранить_Click);

					Button_Сохранить.TabIndex = TabIndex++;




					TextBox_Имя_Файла.Location =
					new Point
					(
						x: Button_Сохранить.Right + 4,
						y: Button_Сохранить.Top + 1
					);

					TextBox_Имя_Файла.Height = 24;

					TextBox_Имя_Файла.TextChanged += new EventHandler(TextBox_Имя_Файла_TextChanged);

					TextBox_Имя_Файла.TabIndex = TabIndex++;




					Button_Загрузить.Text = String.Empty;

					Button_Загрузить.Size =
					new Size
					(
						width: 26,
						height: 26
					);

					Button_Загрузить.Top = Button_Сохранить.Top;

					//Button_Загрузить.Image = Properties.Resources.Глаз_16;

					Button_Загрузить.Click += new EventHandler(Button_Загрузить_Click);

					Button_Загрузить.TabIndex = TabIndex++;




					Button_Удалить.Text = String.Empty;

					Button_Удалить.Top = Button_Сохранить.Top;

					Button_Удалить.Size =
					new Size
					(
						width: 26,
						height: 26
					);

					Button_Удалить.Click += new EventHandler(Button_Удалить_Click);

					Button_Удалить.TabIndex = TabIndex++;




					Label_Длина_Тела.Text = "Длина тела:";

					Label_Длина_Тела.Location =
					new Point
					(
						x: Label_Имя_Файла.Left,
						y: TextBox_Имя_Файла.Bottom + 8
					);

					Label_Длина_Тела.AutoSize = true;

					Label_Длина_Тела.TabIndex = TabIndex++;




					TextBox_Длина_Тела.Location =
					new Point
					(
						x: Label_Длина_Тела.Right + 8,
						y: Label_Длина_Тела.Top - 3
					);

					TextBox_Длина_Тела.Size =
					new Size
					(
						width: 100,
						height: 24
					);

					TextBox_Длина_Тела.ReadOnly = true;

					TextBox_Длина_Тела.TextAlign = HorizontalAlignment.Center;

					TextBox_Длина_Тела.TabIndex = TabIndex++;




					Label_Комментарий.Text = "Комментарий файлового секрета:";

					Label_Комментарий.Location =
					new Point
					(
						x: 5,
						y: TextBox_Длина_Тела.Bottom + 32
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

					TextBox_Комментарий.Height = 92;

					TextBox_Комментарий.ScrollBars = ScrollBars.Both;

					TextBox_Комментарий.TextChanged += new EventHandler(TextBox_Комментарий_TextChanged);

					TextBox_Комментарий.TabIndex = TabIndex++;




					Controls.Add(Label_Имя);

					Controls.Add(TextBox_Имя);

					Controls.Add(Button_Выбор);

					Controls.Add(Label_Имя_Файла);

					Controls.Add(Button_Сохранить);

					Controls.Add(TextBox_Имя_Файла);

					Controls.Add(Button_Загрузить);

					Controls.Add(Button_Удалить);

					Controls.Add(Label_Длина_Тела);

					Controls.Add(TextBox_Длина_Тела);

					Controls.Add(Label_Комментарий);

					Controls.Add(TextBox_Комментарий);




					ResumeLayout(false);
				}
			}
		}
	}
}
