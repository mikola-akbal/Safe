namespace Safe.Формы
{
	partial class Form_Открыть
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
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
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			Label_Введите_Пароль = new Label();
			TextBox_Пароль = new TextBox();
			Button_Открыть = new Button();
			Button_Отмена = new Button();
			Button_О_Программе = new Button();
			PictureBox_Картинка_Приложения = new PictureBox();
			Button_Лицензия = new Button();
			((System.ComponentModel.ISupportInitialize)PictureBox_Картинка_Приложения).BeginInit();
			SuspendLayout();
			// 
			// Label_Введите_Пароль
			// 
			Label_Введите_Пароль.AutoSize = true;
			Label_Введите_Пароль.Location = new Point(111, 9);
			Label_Введите_Пароль.Name = "Label_Введите_Пароль";
			Label_Введите_Пароль.Size = new Size(143, 17);
			Label_Введите_Пароль.TabIndex = 0;
			Label_Введите_Пароль.Text = "Введите пароль:";
			// 
			// TextBox_Пароль
			// 
			TextBox_Пароль.ForeColor = Color.Navy;
			TextBox_Пароль.Location = new Point(111, 29);
			TextBox_Пароль.Name = "TextBox_Пароль";
			TextBox_Пароль.PasswordChar = '●';
			TextBox_Пароль.Size = new Size(400, 24);
			TextBox_Пароль.TabIndex = 1;
			TextBox_Пароль.TextAlign = HorizontalAlignment.Center;
			// 
			// Button_Открыть
			// 
			Button_Открыть.Location = new Point(110, 64);
			Button_Открыть.Name = "Button_Открыть";
			Button_Открыть.Size = new Size(150, 36);
			Button_Открыть.TabIndex = 2;
			Button_Открыть.Text = "Открыть";
			Button_Открыть.UseVisualStyleBackColor = true;
			Button_Открыть.Click += Button_Открыть_Click;
			// 
			// Button_Отмена
			// 
			Button_Отмена.DialogResult = DialogResult.Cancel;
			Button_Отмена.Location = new Point(270, 64);
			Button_Отмена.Name = "Button_Отмена";
			Button_Отмена.Size = new Size(150, 36);
			Button_Отмена.TabIndex = 3;
			Button_Отмена.Text = "Отмена";
			Button_Отмена.UseVisualStyleBackColor = true;
			Button_Отмена.Click += Button_Отмена_Click;
			// 
			// Button_О_Программе
			// 
			Button_О_Программе.Image = Properties.Resources.Помощь_16;
			Button_О_Программе.Location = new Point(476, 64);
			Button_О_Программе.Name = "Button_О_Программе";
			Button_О_Программе.Size = new Size(36, 36);
			Button_О_Программе.TabIndex = 5;
			Button_О_Программе.UseVisualStyleBackColor = true;
			Button_О_Программе.Click += Button_О_Программе_Click;
			// 
			// PictureBox_Картинка_Приложения
			// 
			PictureBox_Картинка_Приложения.Image = Properties.Resources.Картинка_Приложения_87;
			PictureBox_Картинка_Приложения.Location = new Point(12, 12);
			PictureBox_Картинка_Приложения.Name = "PictureBox_Картинка_Приложения";
			PictureBox_Картинка_Приложения.Size = new Size(87, 87);
			PictureBox_Картинка_Приложения.TabIndex = 5;
			PictureBox_Картинка_Приложения.TabStop = false;
			// 
			// Button_Лицензия
			// 
			Button_Лицензия.Image = Properties.Resources.Лицензия_16;
			Button_Лицензия.Location = new Point(430, 64);
			Button_Лицензия.Name = "Button_Лицензия";
			Button_Лицензия.Size = new Size(36, 36);
			Button_Лицензия.TabIndex = 4;
			Button_Лицензия.UseVisualStyleBackColor = true;
			Button_Лицензия.Click += Button_Лицензия_Click;
			// 
			// Form_Открыть
			// 
			AcceptButton = Button_Открыть;
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			CancelButton = Button_Отмена;
			ClientSize = new Size(523, 111);
			Controls.Add(Button_Лицензия);
			Controls.Add(PictureBox_Картинка_Приложения);
			Controls.Add(Button_О_Программе);
			Controls.Add(Button_Открыть);
			Controls.Add(TextBox_Пароль);
			Controls.Add(Label_Введите_Пароль);
			Controls.Add(Button_Отмена);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			MaximizeBox = false;
			Name = "Form_Открыть";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Открыть Safe";
			FormClosed += Form_FormClosed;
			((System.ComponentModel.ISupportInitialize)PictureBox_Картинка_Приложения).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label Label_Введите_Пароль;
		private TextBox TextBox_Пароль;
		private Button Button_Открыть;
		private Button Button_Отмена;
		private Button Button_О_Программе;
		private PictureBox PictureBox_Картинка_Приложения;
		private Button Button_Лицензия;
	}
}