namespace
Safe.Формы
{
	partial class Form_Изменение_Пароля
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
			Label_Текущий_Пароль = new Label();
			TextBox_Текущий_Пароль = new TextBox();
			Label_Новый_Пароль = new Label();
			TextBox_Новый_Пароль = new TextBox();
			Label_Подтверждение = new Label();
			TextBox_Подтверждение = new TextBox();
			Button_Изменить = new Button();
			Button_Отмена = new Button();
			SuspendLayout();
			// 
			// Label_Текущий_Пароль
			// 
			Label_Текущий_Пароль.AutoSize = true;
			Label_Текущий_Пароль.Location = new Point(12, 9);
			Label_Текущий_Пароль.Name = "Label_Текущий_Пароль";
			Label_Текущий_Пароль.Size = new Size(143, 17);
			Label_Текущий_Пароль.TabIndex = 0;
			Label_Текущий_Пароль.Text = "Текущий пароль:";
			// 
			// TextBox_Текущий_Пароль
			// 
			TextBox_Текущий_Пароль.ForeColor = Color.ForestGreen;
			TextBox_Текущий_Пароль.Location = new Point(12, 29);
			TextBox_Текущий_Пароль.Name = "TextBox_Текущий_Пароль";
			TextBox_Текущий_Пароль.PasswordChar = '●';
			TextBox_Текущий_Пароль.Size = new Size(377, 24);
			TextBox_Текущий_Пароль.TabIndex = 1;
			TextBox_Текущий_Пароль.TextAlign = HorizontalAlignment.Center;
			// 
			// Label_Новый_Пароль
			// 
			Label_Новый_Пароль.AutoSize = true;
			Label_Новый_Пароль.Location = new Point(12, 109);
			Label_Новый_Пароль.Name = "Label_Новый_Пароль";
			Label_Новый_Пароль.Size = new Size(125, 17);
			Label_Новый_Пароль.TabIndex = 2;
			Label_Новый_Пароль.Text = "Новый пароль:";
			// 
			// TextBox_Новый_Пароль
			// 
			TextBox_Новый_Пароль.ForeColor = Color.Blue;
			TextBox_Новый_Пароль.Location = new Point(12, 129);
			TextBox_Новый_Пароль.Name = "TextBox_Новый_Пароль";
			TextBox_Новый_Пароль.PasswordChar = '●';
			TextBox_Новый_Пароль.Size = new Size(377, 24);
			TextBox_Новый_Пароль.TabIndex = 3;
			TextBox_Новый_Пароль.TextAlign = HorizontalAlignment.Center;
			// 
			// Label_Подтверждение
			// 
			Label_Подтверждение.AutoSize = true;
			Label_Подтверждение.Location = new Point(12, 165);
			Label_Подтверждение.Name = "Label_Подтверждение";
			Label_Подтверждение.Size = new Size(134, 17);
			Label_Подтверждение.TabIndex = 4;
			Label_Подтверждение.Text = "Подтверждение:";
			// 
			// TextBox_Подтверждение
			// 
			TextBox_Подтверждение.ForeColor = Color.Blue;
			TextBox_Подтверждение.Location = new Point(12, 185);
			TextBox_Подтверждение.Name = "TextBox_Подтверждение";
			TextBox_Подтверждение.PasswordChar = '●';
			TextBox_Подтверждение.Size = new Size(377, 24);
			TextBox_Подтверждение.TabIndex = 5;
			TextBox_Подтверждение.TextAlign = HorizontalAlignment.Center;
			// 
			// Button_Изменить
			// 
			Button_Изменить.ForeColor = Color.Blue;
			Button_Изменить.Location = new Point(11, 220);
			Button_Изменить.Name = "Button_Изменить";
			Button_Изменить.Size = new Size(134, 32);
			Button_Изменить.TabIndex = 6;
			Button_Изменить.Text = "Изменить";
			Button_Изменить.UseVisualStyleBackColor = true;
			Button_Изменить.Click += Button_Изменить_Click;
			// 
			// Button_Отмена
			// 
			Button_Отмена.Location = new Point(256, 220);
			Button_Отмена.Name = "Button_Отмена";
			Button_Отмена.Size = new Size(134, 32);
			Button_Отмена.TabIndex = 7;
			Button_Отмена.Text = "Отмена";
			Button_Отмена.UseVisualStyleBackColor = true;
			Button_Отмена.Click += Button_Отмена_Click;
			// 
			// Form_Изменение_Пароля
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(401, 263);
			Controls.Add(Button_Отмена);
			Controls.Add(Button_Изменить);
			Controls.Add(TextBox_Подтверждение);
			Controls.Add(Label_Подтверждение);
			Controls.Add(TextBox_Новый_Пароль);
			Controls.Add(Label_Новый_Пароль);
			Controls.Add(TextBox_Текущий_Пароль);
			Controls.Add(Label_Текущий_Пароль);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_Изменение_Пароля";
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Изменение пароля";
			FormClosing += Form_Изменение_Пароля_FormClosing;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label Label_Текущий_Пароль;
		private TextBox TextBox_Текущий_Пароль;
		private Label Label_Новый_Пароль;
		private TextBox TextBox_Новый_Пароль;
		private Label Label_Подтверждение;
		private TextBox TextBox_Подтверждение;
		private Button Button_Изменить;
		private Button Button_Отмена;
	}
}