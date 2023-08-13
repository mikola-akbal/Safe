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
			Button_Хэш_Компьютера_Вставить = new Button();
			TextBox_Хэш_Компьютера = new TextBox();
			TextBox_Пароль = new TextBox();
			Label_Пароль = new Label();
			Button_Путь_Выбрать = new Button();
			TextBox_Путь = new TextBox();
			Label_Путь = new Label();
			TabControl_Главный = new TabControl();
			TabPage_Ключи_Лицензирования = new TabPage();
			TabPage_Хэш_Компьютера = new TabPage();
			TabControl_Главный.SuspendLayout();
			TabPage_Ключи_Лицензирования.SuspendLayout();
			TabPage_Хэш_Компьютера.SuspendLayout();
			SuspendLayout();
			// 
			// Button_Подписать
			// 
			Button_Подписать.Location = new Point(218, 193);
			Button_Подписать.Margin = new Padding(4, 3, 4, 3);
			Button_Подписать.Name = "Button_Подписать";
			Button_Подписать.Size = new Size(173, 36);
			Button_Подписать.TabIndex = 17;
			Button_Подписать.Text = "Подписать";
			Button_Подписать.UseVisualStyleBackColor = true;
			Button_Подписать.Click += Button_Подписать_Click;
			// 
			// Button_Хэш_Компьютера_Вставить
			// 
			Button_Хэш_Компьютера_Вставить.Image = Properties.Resources.Вставить_16;
			Button_Хэш_Компьютера_Вставить.Location = new Point(595, 15);
			Button_Хэш_Компьютера_Вставить.Margin = new Padding(4, 3, 4, 3);
			Button_Хэш_Компьютера_Вставить.Name = "Button_Хэш_Компьютера_Вставить";
			Button_Хэш_Компьютера_Вставить.Size = new Size(26, 26);
			Button_Хэш_Компьютера_Вставить.TabIndex = 16;
			Button_Хэш_Компьютера_Вставить.UseVisualStyleBackColor = true;
			Button_Хэш_Компьютера_Вставить.Click += Button_Хэш_Компьютера_Вставить_Click;
			// 
			// TextBox_Хэш_Компьютера
			// 
			TextBox_Хэш_Компьютера.Location = new Point(18, 16);
			TextBox_Хэш_Компьютера.Margin = new Padding(4, 3, 4, 3);
			TextBox_Хэш_Компьютера.Multiline = true;
			TextBox_Хэш_Компьютера.Name = "TextBox_Хэш_Компьютера";
			TextBox_Хэш_Компьютера.ScrollBars = ScrollBars.Vertical;
			TextBox_Хэш_Компьютера.Size = new Size(569, 106);
			TextBox_Хэш_Компьютера.TabIndex = 15;
			// 
			// TextBox_Пароль
			// 
			TextBox_Пароль.ForeColor = Color.Navy;
			TextBox_Пароль.Location = new Point(21, 102);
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
			Label_Пароль.Location = new Point(21, 80);
			Label_Пароль.Margin = new Padding(4, 0, 4, 0);
			Label_Пароль.Name = "Label_Пароль";
			Label_Пароль.Size = new Size(269, 17);
			Label_Пароль.TabIndex = 12;
			Label_Пароль.Text = "Пароль Зашифрованного Пакета:";
			// 
			// Button_Путь_Выбрать
			// 
			Button_Путь_Выбрать.Image = Properties.Resources.Папка_16;
			Button_Путь_Выбрать.Location = new Point(598, 37);
			Button_Путь_Выбрать.Margin = new Padding(4, 3, 4, 3);
			Button_Путь_Выбрать.Name = "Button_Путь_Выбрать";
			Button_Путь_Выбрать.Size = new Size(26, 26);
			Button_Путь_Выбрать.TabIndex = 11;
			Button_Путь_Выбрать.UseVisualStyleBackColor = true;
			Button_Путь_Выбрать.Click += Button_Путь_Выбрать_Click;
			// 
			// TextBox_Путь
			// 
			TextBox_Путь.Location = new Point(21, 38);
			TextBox_Путь.Margin = new Padding(4, 3, 4, 3);
			TextBox_Путь.Name = "TextBox_Путь";
			TextBox_Путь.Size = new Size(569, 24);
			TextBox_Путь.TabIndex = 10;
			// 
			// Label_Путь
			// 
			Label_Путь.AutoSize = true;
			Label_Путь.Location = new Point(21, 18);
			Label_Путь.Margin = new Padding(4, 0, 4, 0);
			Label_Путь.Name = "Label_Путь";
			Label_Путь.Size = new Size(377, 17);
			Label_Путь.TabIndex = 9;
			Label_Путь.Text = "Путь к RSA Ключам в Зашифрованном Пакете:";
			// 
			// TabControl_Главный
			// 
			TabControl_Главный.Controls.Add(TabPage_Ключи_Лицензирования);
			TabControl_Главный.Controls.Add(TabPage_Хэш_Компьютера);
			TabControl_Главный.Location = new Point(0, 0);
			TabControl_Главный.Name = "TabControl_Главный";
			TabControl_Главный.SelectedIndex = 0;
			TabControl_Главный.Size = new Size(640, 178);
			TabControl_Главный.TabIndex = 18;
			// 
			// TabPage_Ключи_Лицензирования
			// 
			TabPage_Ключи_Лицензирования.BackColor = SystemColors.Control;
			TabPage_Ключи_Лицензирования.Controls.Add(Label_Путь);
			TabPage_Ключи_Лицензирования.Controls.Add(TextBox_Путь);
			TabPage_Ключи_Лицензирования.Controls.Add(Button_Путь_Выбрать);
			TabPage_Ключи_Лицензирования.Controls.Add(Label_Пароль);
			TabPage_Ключи_Лицензирования.Controls.Add(TextBox_Пароль);
			TabPage_Ключи_Лицензирования.Location = new Point(4, 26);
			TabPage_Ключи_Лицензирования.Name = "TabPage_Ключи_Лицензирования";
			TabPage_Ключи_Лицензирования.Padding = new Padding(3);
			TabPage_Ключи_Лицензирования.Size = new Size(632, 148);
			TabPage_Ключи_Лицензирования.TabIndex = 0;
			TabPage_Ключи_Лицензирования.Text = "Ключи Лицензирования";
			// 
			// TabPage_Хэш_Компьютера
			// 
			TabPage_Хэш_Компьютера.BackColor = SystemColors.Control;
			TabPage_Хэш_Компьютера.Controls.Add(TextBox_Хэш_Компьютера);
			TabPage_Хэш_Компьютера.Controls.Add(Button_Хэш_Компьютера_Вставить);
			TabPage_Хэш_Компьютера.Location = new Point(4, 26);
			TabPage_Хэш_Компьютера.Name = "TabPage_Хэш_Компьютера";
			TabPage_Хэш_Компьютера.Padding = new Padding(3);
			TabPage_Хэш_Компьютера.Size = new Size(632, 148);
			TabPage_Хэш_Компьютера.TabIndex = 1;
			TabPage_Хэш_Компьютера.Text = "Хэш компьютера";
			// 
			// Form_Главная
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(640, 250);
			Controls.Add(TabControl_Главный);
			Controls.Add(Button_Подписать);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			Name = "Form_Главная";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Safe.Licensing";
			FormClosed += Form_Главная_FormClosed;
			TabControl_Главный.ResumeLayout(false);
			TabPage_Ключи_Лицензирования.ResumeLayout(false);
			TabPage_Ключи_Лицензирования.PerformLayout();
			TabPage_Хэш_Компьютера.ResumeLayout(false);
			TabPage_Хэш_Компьютера.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private Button Button_Подписать;
		private Button Button_Хэш_Компьютера_Вставить;
		private TextBox TextBox_Хэш_Компьютера;
		private TextBox TextBox_Пароль;
		private Label Label_Пароль;
		private Button Button_Путь_Выбрать;
		private TextBox TextBox_Путь;
		private Label Label_Путь;
		private TabControl TabControl_Главный;
		private TabPage TabPage_Ключи_Лицензирования;
		private TabPage TabPage_Хэш_Компьютера;
	}
}