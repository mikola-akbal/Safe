namespace
Safe.Формы
{
	public
	partial
	class
	Form_Сообщение
	{
		/// <summary>
		/// Создаёт Form "Сообщение" с указанным Текстом, Заголовком, Кнопками и Иконками
		/// </summary>
		/// 
		/// <param name="Текст">Текст сообщения, может быть равен null</param>
		/// <param name="Заголовок">Заголовок сообщения, может быть равен null</param>
		/// <param name="Кнопки">Кнопки</param>
		/// <param name="Первая_Иконка">Первая иконка, может быть равна null</param>
		/// <param name="Вторая_Иконка">Вторая иконка, может быть равна null</param>
		public
		Form_Сообщение
		(
			object Родительский_Объект,
			string Текст,
			string Заголовок,
			Кнопки Кнопки,
			Image Первая_Иконка,
			Image Вторая_Иконка
		)
		{
			InitializeComponent();




			if (Текст == null)
			{
				Текст =
				String.Empty;
			}




			if (Первая_Иконка != null)
			{
				PictureBox_Первый = new PictureBox();
			}

			if (Вторая_Иконка != null)
			{
				PictureBox_Второй = new PictureBox();
			}

			TextBox_Текст = new TextBox();

			switch (Кнопки)
			{
				case Кнопки.OK:
					{
						Button_OK = new Button();

						break;
					}

				case Кнопки.OK_Отмена:
					{
						Button_OK = new Button();

						Button_Отмена = new Button();

						break;
					}

				case Кнопки.Да_Нет_Отмена:
					{
						Button_Да = new Button();

						Button_Нет = new Button();

						Button_Отмена = new Button();

						break;
					}

				default:
					{
						throw
						new
						ArgumentException($"Неизвестное значение параметра Кнопки. Кнопки = {Кнопки}.");
					}
			}




			SuspendLayout();




			if (Application.OpenForms.Count > 0)
			{
				ShowInTaskbar = false;

				ShowIcon = false;

				StartPosition = FormStartPosition.CenterParent;
			}
			else
			{
				ShowInTaskbar = true;

				ShowIcon = true;

				Icon = Properties.Resources.Иконка_Приложения;

				StartPosition = FormStartPosition.CenterScreen;
			}




			if (Заголовок != null)
			{
				Text = Заголовок;
			}
			else
			{
				Text = Перевод.Получить("Safe");
			}




			int
			TabIndex = 0;




			if (PictureBox_Первый != null)
			{
				PictureBox_Первый.Image = Первая_Иконка;
			}




			if (PictureBox_Второй != null)
			{
				PictureBox_Второй.Image = Вторая_Иконка;
			}




			TextBox_Текст.Text = Текст;

			TextBox_Текст.Multiline = true;

			TextBox_Текст.ReadOnly = true;

			TextBox_Текст.BorderStyle = BorderStyle.None;

			TextBox_Текст.Font = Font; // Для правильного вычисления размера TextBox - вычисления производятся до добавления TextBox в форму

			TextBox_Текст.TabIndex = TabIndex++;




			if (Button_OK != null)
			{
				Button_OK.Text = Перевод.Получить("OK");

				Button_OK.Click += Button_OK_Click;

				Button_OK.UseVisualStyleBackColor = true;

				Button_OK.TabIndex = TabIndex++;
			}

			if (Button_Да != null)
			{
				Button_Да.Text = Перевод.Получить("Да");

				Button_Да.Click += Button_Да_Click;

				Button_Да.UseVisualStyleBackColor = true;

				Button_Да.TabIndex = TabIndex++;
			}

			if (Button_Нет != null)
			{
				Button_Нет.Text = Перевод.Получить("Нет");

				Button_Нет.Click += Button_Нет_Click;

				Button_Нет.UseVisualStyleBackColor = true;

				Button_Нет.TabIndex = TabIndex++;
			}

			if (Button_Отмена != null)
			{
				Button_Отмена.Text = Перевод.Получить("Отмена");

				Button_Отмена.Click += Button_Отмена_Click;

				Button_Отмена.UseVisualStyleBackColor = true;

				Button_Отмена.TabIndex = TabIndex++;
			}




			Установить_Положения_И_Размеры(Родительский_Объект);




			if (PictureBox_Первый != null)
			{
				Controls.Add(PictureBox_Первый);
			}

			if (PictureBox_Второй != null)
			{
				Controls.Add(PictureBox_Второй);
			}

			Controls.Add(TextBox_Текст);

			if (Button_OK != null)
			{
				Controls.Add(Button_OK);
			}

			if (Button_Да != null)
			{
				Controls.Add(Button_Да);
			}

			if (Button_Нет != null)
			{
				Controls.Add(Button_Нет);
			}

			if (Button_Отмена != null)
			{
				Controls.Add(Button_Отмена);
			}




			if (Button_Отмена != null)
			{
				ActiveControl =
				Button_Отмена;
			}
			else if (Button_OK != null)
			{
				ActiveControl =
				Button_OK;
			}




			ResumeLayout();
		}
	}
}
