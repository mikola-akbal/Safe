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
			Panel_Строковый_Секрет
			{
				public
				Panel_Строковый_Секрет
				(
					Guid Id_Строкового_Секрета,
					Size Размер
				)
				{
					this.Id_Строкового_Секрета = Id_Строкового_Секрета;




					Label_Имя = new Label();

					Button_Имя_Копировать = new Button();

					TextBox_Имя = new TextBox();

					Button_Имя_Вставить = new Button();

					Button_Имя_Выбор = new Button();

					Label_Значение = new Label();

					Button_Значение_Копировать = new Button();

					Button_Значение_Выбор = new Button();

					TextBox_Значение = new TextBox();

					PictureBox_Значение_Видимость = new PictureBox();

					Button_Генерирование_Пароля = new Button();

					Button_Значение_Вставить = new Button();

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




					Label_Имя.Text = "Имя Строкового Секрета:";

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




					Label_Значение.Text = "Значение Строкового Секрета:";

					Label_Значение.Location =
					new Point
					(
						x:		5,
						y:		TextBox_Имя.Bottom + 11
					);

					Label_Значение.AutoSize = true;

					Label_Значение.TabIndex = TabIndex++;




					Button_Значение_Копировать.Text = String.Empty;

					Button_Значение_Копировать.Location =
					new Point
					(
						x:		Button_Имя_Копировать.Left,
						y:		Label_Значение.Bottom - 4
					);

					Button_Значение_Копировать.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Значение_Копировать.UseVisualStyleBackColor = true;

					Button_Значение_Копировать.Image = Properties.Resources.Копировать_16;

					Button_Значение_Копировать.Click += Button_Значение_Копировать_Click;

					Button_Значение_Копировать.TabIndex = TabIndex++;




					Button_Значение_Выбор.Text = String.Empty;

					Button_Значение_Выбор.Top = Button_Значение_Копировать.Top;

					Button_Значение_Выбор.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Значение_Выбор.UseVisualStyleBackColor = true;

					Button_Значение_Выбор.Image = Properties.Resources.Треугольник_Вниз_16;

					Button_Значение_Выбор.Click += Button_Значение_Выбор_Click;

					Button_Значение_Выбор.TabIndex = TabIndex++;




					TextBox_Значение.Location =
					new Point
					(
						x:		Button_Значение_Копировать.Right + 4,
						y:		Button_Значение_Копировать.Top + 1
					);

					TextBox_Значение.Multiline = true;

					TextBox_Значение.Height = 92;

					TextBox_Значение.ScrollBars = ScrollBars.Both;

					TextBox_Значение.TextChanged += TextBox_Значение_TextChanged;

					TextBox_Значение.KeyPress += TextBox_Значение_KeyPress;

					TextBox_Значение.TabIndex = TabIndex++;




					PictureBox_Значение_Видимость.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					PictureBox_Значение_Видимость.Location =
					new Point
					(
						x:		Button_Значение_Копировать.Left,
						y:		TextBox_Значение.Bottom - PictureBox_Значение_Видимость.Height + 1
					);

					PictureBox_Значение_Видимость.SizeMode = PictureBoxSizeMode.CenterImage;

					PictureBox_Значение_Видимость.Click += PictureBox_Значение_Видимость_Click;

					PictureBox_Значение_Видимость.TabIndex = TabIndex++;




					Button_Генерирование_Пароля.Text = String.Empty;

					Button_Генерирование_Пароля.Top = PictureBox_Значение_Видимость.Top;

					Button_Генерирование_Пароля.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Генерирование_Пароля.UseVisualStyleBackColor = true;

					Button_Генерирование_Пароля.Click += Button_Генерирование_Пароля_Click;

					Button_Генерирование_Пароля.TabIndex = TabIndex++;




					Button_Значение_Вставить.Text = String.Empty;

					Button_Значение_Вставить.Top = Button_Значение_Выбор.Top + (Button_Генерирование_Пароля.Top - Button_Значение_Выбор.Top) / 2;

					Button_Значение_Вставить.Size =
					new Size
					(
						width:		26,
						height:		26
					);

					Button_Значение_Вставить.UseVisualStyleBackColor = true;

					Button_Значение_Вставить.Image = Properties.Resources.Вставить_16;

					Button_Значение_Вставить.Click += Button_Значение_Вставить_Click;

					Button_Значение_Вставить.TabIndex = TabIndex++;




					Label_Комментарий.Text = "Комментарий Строкового Секрета:";

					Label_Комментарий.Location =
					new Point
					(
						x:		5,
						y:		TextBox_Значение.Bottom + 11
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

					Controls.Add(Label_Значение);

					Controls.Add(Button_Значение_Копировать);

					Controls.Add(Button_Значение_Выбор);

					Controls.Add(TextBox_Значение);

					Controls.Add(PictureBox_Значение_Видимость);

					Controls.Add(Button_Генерирование_Пароля);

					Controls.Add(Button_Значение_Вставить);

					Controls.Add(Label_Комментарий);

					Controls.Add(TextBox_Комментарий);




					ResumeLayout();
				}
			}
		}
	}
}
