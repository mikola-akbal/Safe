using System;
using System.Drawing;
using System.Windows.Forms;




namespace Сейф.Формы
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

			if (Заголовок == null)
			{
				Заголовок =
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




			Icon = Properties.Resources.Иконка_Приложения;




			if (Parent != null)
			{
				ShowInTaskbar = false;

				StartPosition = FormStartPosition.CenterParent;
			}
			else
			{
				ShowInTaskbar = true;

				StartPosition = FormStartPosition.CenterScreen;
			}




			Text = Заголовок;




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

			TextBox_Текст.ScrollBars = ScrollBars.Vertical;

			TextBox_Текст.TabIndex = TabIndex++;




			var
			Размер_Кнопок =
			new Size
			(
				width:		140,
				height:		36
			);




			if (Button_OK != null)
			{
				Button_OK.Text = "OK";

				Button_OK.Size = Размер_Кнопок;

				Button_OK.Click += new EventHandler(Button_OK_Click);

				Button_OK.UseVisualStyleBackColor = true;

				Button_OK.TabIndex = TabIndex++;
			}

			if (Button_Да != null)
			{
				Button_Да.Text = "Да";

				Button_Да.Size = Размер_Кнопок;

				Button_Да.Click += new EventHandler(Button_Да_Click);

				Button_Да.UseVisualStyleBackColor = true;

				Button_Да.TabIndex = TabIndex++;
			}

			if (Button_Нет != null)
			{
				Button_Нет.Text = "Нет";

				Button_Нет.Size = Размер_Кнопок;

				Button_Нет.Click += new EventHandler(Button_Нет_Click);

				Button_Нет.UseVisualStyleBackColor = true;

				Button_Нет.TabIndex = TabIndex++;
			}

			if (Button_Отмена != null)
			{
				Button_Отмена.Text = "Отмена";

				Button_Отмена.Size = Размер_Кнопок;

				Button_Отмена.Click += new EventHandler(Button_Отмена_Click);

				Button_Отмена.UseVisualStyleBackColor = true;

				Button_Отмена.TabIndex = TabIndex++;
			}




			Установить_Положения_И_Размеры();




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
