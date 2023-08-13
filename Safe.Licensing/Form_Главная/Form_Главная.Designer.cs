namespace Safe.Licensing
{
	partial class Form_Главная
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			Button_Подписать = new Button();
			Button_Хэш_Вставить = new Button();
			TextBox_Хэш = new TextBox();
			Label_Хэш = new Label();
			TextBox_Пароль = new TextBox();
			Label_Пароль = new Label();
			Button_Путь_Выбрать = new Button();
			TextBox_Путь = new TextBox();
			Label_Путь = new Label();
			SuspendLayout();
			// 
			// Button_Подписать
			// 
			Button_Подписать.Location = new Point(208, 281);
			Button_Подписать.Margin = new Padding(4, 3, 4, 3);
			Button_Подписать.Name = "Button_Подписать";
			Button_Подписать.Size = new Size(173, 36);
			Button_Подписать.TabIndex = 17;
			Button_Подписать.Text = "Подписать";
			Button_Подписать.UseVisualStyleBackColor = true;
			Button_Подписать.Click += Button_Подписать_Click;
			// 
			// Button_Хэш_Вставить
			// 
			Button_Хэш_Вставить.Image = Properties.Resources.Вставить_16;
			Button_Хэш_Вставить.Location = new Point(590, 158);
			Button_Хэш_Вставить.Margin = new Padding(4, 3, 4, 3);
			Button_Хэш_Вставить.Name = "Button_Хэш_Вставить";
			Button_Хэш_Вставить.Size = new Size(26, 26);
			Button_Хэш_Вставить.TabIndex = 16;
			Button_Хэш_Вставить.UseVisualStyleBackColor = true;
			Button_Хэш_Вставить.Click += Button_Хэш_Вставить_Click;
			// 
			// TextBox_Хэш
			// 
			TextBox_Хэш.Location = new Point(13, 159);
			TextBox_Хэш.Margin = new Padding(4, 3, 4, 3);
			TextBox_Хэш.Multiline = true;
			TextBox_Хэш.Name = "TextBox_Хэш";
			TextBox_Хэш.ScrollBars = ScrollBars.Vertical;
			TextBox_Хэш.Size = new Size(569, 106);
			TextBox_Хэш.TabIndex = 15;
			// 
			// Label_Хэш
			// 
			Label_Хэш.AutoSize = true;
			Label_Хэш.Location = new Point(13, 137);
			Label_Хэш.Margin = new Padding(4, 0, 4, 0);
			Label_Хэш.Name = "Label_Хэш";
			Label_Хэш.Size = new Size(44, 17);
			Label_Хэш.TabIndex = 14;
			Label_Хэш.Text = "Хэш:";
			// 
			// TextBox_Пароль
			// 
			TextBox_Пароль.ForeColor = Color.Navy;
			TextBox_Пароль.Location = new Point(13, 97);
			TextBox_Пароль.Margin = new Padding(4, 3, 4, 3);
			TextBox_Пароль.Name = "TextBox_Пароль";
			TextBox_Пароль.PasswordChar = '●';
			TextBox_Пароль.Size = new Size(569, 24);
			TextBox_Пароль.TabIndex = 13;
			TextBox_Пароль.TextAlign = HorizontalAlignment.Center;
			// 
			// Label_Пароль
			// 
			Label_Пароль.AutoSize = true;
			Label_Пароль.Location = new Point(13, 75);
			Label_Пароль.Margin = new Padding(4, 0, 4, 0);
			Label_Пароль.Name = "Label_Пароль";
			Label_Пароль.Size = new Size(269, 17);
			Label_Пароль.TabIndex = 12;
			Label_Пароль.Text = "Пароль Зашифрованного Пакета:";
			// 
			// Button_Путь_Выбрать
			// 
			Button_Путь_Выбрать.Image = Properties.Resources.Папка_16;
			Button_Путь_Выбрать.Location = new Point(590, 32);
			Button_Путь_Выбрать.Margin = new Padding(4, 3, 4, 3);
			Button_Путь_Выбрать.Name = "Button_Путь_Выбрать";
			Button_Путь_Выбрать.Size = new Size(26, 26);
			Button_Путь_Выбрать.TabIndex = 11;
			Button_Путь_Выбрать.UseVisualStyleBackColor = true;
			Button_Путь_Выбрать.Click += Button_Путь_Выбрать_Click;
			// 
			// TextBox_Путь
			// 
			TextBox_Путь.Location = new Point(13, 33);
			TextBox_Путь.Margin = new Padding(4, 3, 4, 3);
			TextBox_Путь.Name = "TextBox_Путь";
			TextBox_Путь.Size = new Size(569, 24);
			TextBox_Путь.TabIndex = 10;
			// 
			// Label_Путь
			// 
			Label_Путь.AutoSize = true;
			Label_Путь.Location = new Point(13, 13);
			Label_Путь.Margin = new Padding(4, 0, 4, 0);
			Label_Путь.Name = "Label_Путь";
			Label_Путь.Size = new Size(377, 17);
			Label_Путь.TabIndex = 9;
			Label_Путь.Text = "Путь к RSA Ключам в Зашифрованном Пакете:";
			// 
			// Form_Главная
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(625, 336);
			Controls.Add(Button_Подписать);
			Controls.Add(Button_Хэш_Вставить);
			Controls.Add(TextBox_Хэш);
			Controls.Add(Label_Хэш);
			Controls.Add(TextBox_Пароль);
			Controls.Add(Label_Пароль);
			Controls.Add(Button_Путь_Выбрать);
			Controls.Add(TextBox_Путь);
			Controls.Add(Label_Путь);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			Name = "Form_Главная";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Safe.Licensing";
			FormClosed += Form_Главная_FormClosed;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Button Button_Подписать;
		private Button Button_Хэш_Вставить;
		private TextBox TextBox_Хэш;
		private Label Label_Хэш;
		private TextBox TextBox_Пароль;
		private Label Label_Пароль;
		private Button Button_Путь_Выбрать;
		private TextBox TextBox_Путь;
		private Label Label_Путь;
	}
}