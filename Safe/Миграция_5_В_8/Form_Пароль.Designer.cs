namespace Safe
{
	partial class Form_Пароль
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
			label1 = new Label();
			TextBox_Пароль = new TextBox();
			Button_OK = new Button();
			Button_Отмена = new Button();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(12, 9);
			label1.Name = "label1";
			label1.Size = new Size(143, 17);
			label1.TabIndex = 3;
			label1.Text = "Введите пароль:";
			// 
			// TextBox_Пароль
			// 
			TextBox_Пароль.ForeColor = Color.Navy;
			TextBox_Пароль.Location = new Point(12, 29);
			TextBox_Пароль.Name = "TextBox_Пароль";
			TextBox_Пароль.PasswordChar = '●';
			TextBox_Пароль.Size = new Size(347, 24);
			TextBox_Пароль.TabIndex = 0;
			TextBox_Пароль.TextAlign = HorizontalAlignment.Center;
			// 
			// Button_OK
			// 
			Button_OK.Location = new Point(11, 64);
			Button_OK.Name = "Button_OK";
			Button_OK.Size = new Size(130, 36);
			Button_OK.TabIndex = 1;
			Button_OK.Text = "OK";
			Button_OK.UseVisualStyleBackColor = true;
			Button_OK.Click += Button_OK_Click;
			// 
			// Button_Отмена
			// 
			Button_Отмена.Location = new Point(230, 64);
			Button_Отмена.Name = "Button_Отмена";
			Button_Отмена.Size = new Size(130, 36);
			Button_Отмена.TabIndex = 2;
			Button_Отмена.Text = "Отмена";
			Button_Отмена.UseVisualStyleBackColor = true;
			Button_Отмена.Click += Button_Отмена_Click;
			// 
			// Form_Пароль
			// 
			AcceptButton = Button_OK;
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			CancelButton = Button_Отмена;
			ClientSize = new Size(371, 111);
			Controls.Add(Button_Отмена);
			Controls.Add(Button_OK);
			Controls.Add(TextBox_Пароль);
			Controls.Add(label1);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4);
			MaximizeBox = false;
			Name = "Form_Пароль";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Миграция - Пароль";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		public TextBox TextBox_Пароль;
		private Button Button_OK;
		private Button Button_Отмена;
	}
}