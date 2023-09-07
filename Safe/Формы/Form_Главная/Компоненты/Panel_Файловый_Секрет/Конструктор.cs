using Формы;




namespace
Safe.Формы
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
				Panel_Файловый_Секрет
				(
					Guid Id_Файлового_Секрета,
					Size Размер
				)
				{
					this.Id_Файлового_Секрета = Id_Файлового_Секрета;




					Label_Имя = new Label();

					Button_Имя_Копировать = new Button();

					TextBox_Имя = new TextBox();

					Button_Имя_Вставить = new Button();

					Button_Имя_Выбор = new Button();

					Label_Имя_Файла = new Label();

					Button_Сохранить_На_Диск = new Button();

					TextBox_Имя_Файла = new TextBox();

					Button_Загрузить_С_Диска = new Button();

					Button_Удалить = new Button();

					Label_Длина_Тела = new Label();

					TextBox_Длина_Тела = new TextBox();

					Label_Комментарий = new Label();

					TextBox_Комментарий = new TextBox();




					SuspendLayout();




					Отобразить();




					Size = Размер;

					Dock = DockStyle.Fill;

					AutoScroll = true;

					AutoScrollMargin =
					new Size
					(
						width:		0,
						height:		5
					);

					SizeChanged += Panel_SizeChanged;




					int
					TabIndex = 0;




					Label_Имя.Text = "Имя Файлового Секрета:";

					Label_Имя.Location =
					new Point
					(
						x:		5,
						y:		8
					);

					Label_Имя.AutoSize = true;

					Label_Имя.TabIndex = TabIndex++;




					Button_Имя_Копировать.Text = String.Empty;

					Button_Имя_Копировать.Location =
					new Point
					(
						x:		4,
						y:		Label_Имя.Bottom - 4
					);

					Button_Имя_Копировать.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Имя_Копировать.UseVisualStyleBackColor = true;

					Button_Имя_Копировать.Image = Properties.Resources.Копировать_16;

					Button_Имя_Копировать.Click += Button_Имя_Копировать_Click;

					Button_Имя_Копировать.TabIndex = TabIndex++;




					TextBox_Имя.Location =
					new Point
					(
						x:		Button_Имя_Копировать.Right + 4,
						y:		Button_Имя_Копировать.Top + 1
					);

					TextBox_Имя.Height = 24;

					TextBox_Имя.TextAlign = HorizontalAlignment.Center;

					TextBox_Имя.TextChanged += TextBox_Имя_TextChanged;

					TextBox_Имя.KeyPress += TextBox_Имя_KeyPress;

					TextBox_Имя.TabIndex = TabIndex++;




					Button_Имя_Вставить.Text = String.Empty;

					Button_Имя_Вставить.Top = Button_Имя_Копировать.Top;

					Button_Имя_Вставить.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Имя_Вставить.UseVisualStyleBackColor = true;

					Button_Имя_Вставить.Image = Properties.Resources.Вставить_16;

					Button_Имя_Вставить.Click += Button_Имя_Вставить_Click;

					Button_Имя_Вставить.TabIndex = TabIndex++;




					Button_Имя_Выбор.Text = String.Empty;

					Button_Имя_Выбор.Top = Button_Имя_Копировать.Top;

					Button_Имя_Выбор.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Имя_Выбор.UseVisualStyleBackColor = true;

					Button_Имя_Выбор.Image = Properties.Resources.Треугольник_Вниз_16;

					Button_Имя_Выбор.Click += Button_Имя_Выбор_Click;

					Button_Имя_Выбор.TabIndex = TabIndex++;




					Label_Имя_Файла.Text = "Имя Файла:";

					Label_Имя_Файла.Location =
					new Point
					(
						x:		5,
						y:		TextBox_Имя.Bottom + 11
					);

					Label_Имя_Файла.AutoSize = true;

					Label_Имя_Файла.TabIndex = TabIndex++;




					Button_Сохранить_На_Диск.Text = String.Empty;

					Button_Сохранить_На_Диск.Location =
					new Point
					(
						x:		Button_Имя_Копировать.Left,
						y:		Label_Имя_Файла.Bottom - 4
					);

					Button_Сохранить_На_Диск.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Сохранить_На_Диск.UseVisualStyleBackColor = true;

					Button_Сохранить_На_Диск.Image = Properties.Resources.Сохранить_На_Диск_16;

					Button_Сохранить_На_Диск.Click += Button_Сохранить_На_Диск_Click;

					Button_Сохранить_На_Диск.TabIndex = TabIndex++;




					TextBox_Имя_Файла.Location =
					new Point
					(
						x:		Button_Сохранить_На_Диск.Right + 4,
						y:		Button_Сохранить_На_Диск.Top + 1
					);

					TextBox_Имя_Файла.Height = 24;

					TextBox_Имя_Файла.TextAlign = HorizontalAlignment.Center;

					TextBox_Имя_Файла.TextChanged += TextBox_Имя_Файла_TextChanged;

					TextBox_Имя_Файла.KeyPress += TextBox_Имя_Файла_KeyPress;

					TextBox_Имя_Файла.TabIndex = TabIndex++;




					Button_Загрузить_С_Диска.Text = String.Empty;

					Button_Загрузить_С_Диска.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Загрузить_С_Диска.Top = Button_Сохранить_На_Диск.Top;

					Button_Загрузить_С_Диска.UseVisualStyleBackColor = true;

					Button_Загрузить_С_Диска.Image = Properties.Resources.Загрузить_С_Диска_16;

					Button_Загрузить_С_Диска.Click += Button_Загрузить_С_Диска_Click;

					Button_Загрузить_С_Диска.TabIndex = TabIndex++;




					Button_Удалить.Text = String.Empty;

					Button_Удалить.Top = Button_Сохранить_На_Диск.Top;

					Button_Удалить.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Удалить.UseVisualStyleBackColor = true;

					Button_Удалить.Image = Properties.Resources.Удалить_16;

					Button_Удалить.Click += Button_Удалить_Click;

					Button_Удалить.TabIndex = TabIndex++;




					Label_Длина_Тела.Text = "Длина Тела:";

					Label_Длина_Тела.Top = TextBox_Имя_Файла.Bottom + 12;

					Label_Длина_Тела.AutoSize = false;

					Label_Длина_Тела.Font = Шрифт.Стандартный;

					Label_Длина_Тела.Установить_Размер_На_Основе_Текста_И_Шрифта();

					Label_Длина_Тела.TabIndex = TabIndex++;




					TextBox_Длина_Тела.Top = Label_Длина_Тела.Top - 3;

					TextBox_Длина_Тела.Size =
					new Size
					(
						width:		120,
						height:		24
					);

					TextBox_Длина_Тела.ReadOnly = true;

					TextBox_Длина_Тела.TextAlign = HorizontalAlignment.Center;

					TextBox_Длина_Тела.TabIndex = TabIndex++;




					Label_Комментарий.Text = "Комментарий Файлового Секрета:";

					Label_Комментарий.Location =
					new Point
					(
						x:		5,
						y:		TextBox_Длина_Тела.Bottom + 11
					);

					Label_Комментарий.AutoSize = true;

					Label_Комментарий.TabIndex = TabIndex++;




					TextBox_Комментарий.Location =
					new Point
					(
						x:		5,
						y:		Label_Комментарий.Bottom - 3
					);

					TextBox_Комментарий.Multiline = true;

					TextBox_Комментарий.Height = 92;

					TextBox_Комментарий.ScrollBars = ScrollBars.Both;

					TextBox_Комментарий.TextChanged += TextBox_Комментарий_TextChanged;

					TextBox_Комментарий.KeyPress += TextBox_Комментарий_KeyPress;

					TextBox_Комментарий.TabIndex = TabIndex++;




					Установить_Положения_И_Размеры_Элементов();




					Controls.Add(Label_Имя);

					Controls.Add(Button_Имя_Копировать);

					Controls.Add(TextBox_Имя);

					Controls.Add(Button_Имя_Вставить);

					Controls.Add(Button_Имя_Выбор);

					Controls.Add(Label_Имя_Файла);

					Controls.Add(Button_Сохранить_На_Диск);

					Controls.Add(TextBox_Имя_Файла);

					Controls.Add(Button_Загрузить_С_Диска);

					Controls.Add(Button_Удалить);

					Controls.Add(Label_Длина_Тела);

					Controls.Add(TextBox_Длина_Тела);

					Controls.Add(Label_Комментарий);

					Controls.Add(TextBox_Комментарий);




					ResumeLayout();
				}
			}
		}
	}
}
