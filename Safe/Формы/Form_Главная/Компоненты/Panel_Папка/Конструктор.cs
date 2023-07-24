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

					TextBox_Имя = new TextBox();

					Label_Комментарий = new Label();

					TextBox_Комментарий = new TextBox();




					SuspendLayout();




					Отобразить();




					Size = Размер;

					SizeChanged += new EventHandler(Panel_SizeChanged);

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




					TextBox_Имя.Location =
					new Point
					(
						x:		5,
						y:		Label_Имя.Bottom - 3
					);

					TextBox_Имя.Height = 24;

					TextBox_Имя.TextAlign = HorizontalAlignment.Center;

					TextBox_Имя.TextChanged += new EventHandler(TextBox_Имя_TextChanged);

					TextBox_Имя.KeyPress += new KeyPressEventHandler(TextBox_Имя_KeyPress);

					TextBox_Имя.TabIndex = TabIndex++;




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

					TextBox_Комментарий.TextChanged += new EventHandler(TextBox_Комментарий_TextChanged);

					TextBox_Комментарий.KeyPress += new KeyPressEventHandler(TextBox_Комментарий_KeyPress);

					TextBox_Комментарий.TabIndex = TabIndex++;




					Установить_Размеры_Элементов();




					Controls.Add(Label_Имя);

					Controls.Add(TextBox_Имя);

					Controls.Add(Label_Комментарий);

					Controls.Add(TextBox_Комментарий);




					ResumeLayout();
				}
			}
		}
	}
}
