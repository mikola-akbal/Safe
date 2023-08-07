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
			Panel_Папка
			{
				public
				Panel_Папка
				(
					Guid Id_Папки,
					Size Размер
				)
				{
					this.Id_Папки = Id_Папки;




					Label_Имя = new Label();

					Button_Имя_Копировать = new Button();

					TextBox_Имя = new TextBox();

					Button_Имя_Вставить = new Button();

					Label_Комментарий = new Label();

					TextBox_Комментарий = new TextBox();




					SuspendLayout();




					Отобразить();




					Size = Размер;

					SizeChanged += Panel_SizeChanged;

					Dock = DockStyle.Fill;




					int
					TabIndex = 0;




					Label_Имя.Text = "Имя Папки:";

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
						x:		Label_Имя.Left - 1,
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




					Label_Комментарий.Text = "Комментарий Папки:";

					Label_Комментарий.Location =
					new Point
					(
						x:		5,
						y:		TextBox_Имя.Bottom + 11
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

					Controls.Add(Label_Комментарий);

					Controls.Add(TextBox_Комментарий);




					ResumeLayout();
				}
			}
		}
	}
}
