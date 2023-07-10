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
			this.Label_Введите_Пароль = new System.Windows.Forms.Label();
			this.TextBox_Пароль = new System.Windows.Forms.TextBox();
			this.Button_Открыть = new System.Windows.Forms.Button();
			this.Button_Отмена = new System.Windows.Forms.Button();
			this.Button_О_Программе = new System.Windows.Forms.Button();
			this.PictureBox_Картинка_Приложения = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.PictureBox_Картинка_Приложения)).BeginInit();
			this.SuspendLayout();
			// 
			// Label_Введите_Пароль
			// 
			this.Label_Введите_Пароль.AutoSize = true;
			this.Label_Введите_Пароль.Location = new System.Drawing.Point(111, 9);
			this.Label_Введите_Пароль.Name = "Label_Введите_Пароль";
			this.Label_Введите_Пароль.Size = new System.Drawing.Size(143, 17);
			this.Label_Введите_Пароль.TabIndex = 0;
			this.Label_Введите_Пароль.Text = "Введите пароль:";
			// 
			// TextBox_Пароль
			// 
			this.TextBox_Пароль.ForeColor = System.Drawing.Color.Navy;
			this.TextBox_Пароль.Location = new System.Drawing.Point(111, 29);
			this.TextBox_Пароль.Name = "TextBox_Пароль";
			this.TextBox_Пароль.PasswordChar = '●';
			this.TextBox_Пароль.Size = new System.Drawing.Size(354, 24);
			this.TextBox_Пароль.TabIndex = 1;
			this.TextBox_Пароль.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// Button_Открыть
			// 
			this.Button_Открыть.Location = new System.Drawing.Point(110, 64);
			this.Button_Открыть.Name = "Button_Открыть";
			this.Button_Открыть.Size = new System.Drawing.Size(150, 36);
			this.Button_Открыть.TabIndex = 2;
			this.Button_Открыть.Text = "Открыть";
			this.Button_Открыть.UseVisualStyleBackColor = true;
			this.Button_Открыть.Click += new System.EventHandler(this.Button_Открыть_Click);
			// 
			// Button_Отмена
			// 
			this.Button_Отмена.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.Button_Отмена.Location = new System.Drawing.Point(270, 64);
			this.Button_Отмена.Name = "Button_Отмена";
			this.Button_Отмена.Size = new System.Drawing.Size(150, 36);
			this.Button_Отмена.TabIndex = 3;
			this.Button_Отмена.Text = "Отмена";
			this.Button_Отмена.UseVisualStyleBackColor = true;
			this.Button_Отмена.Click += new System.EventHandler(this.Button_Отмена_Click);
			// 
			// Button_О_Программе
			// 
			this.Button_О_Программе.Image = global::Safe.Properties.Resources.Помощь_16;
			this.Button_О_Программе.Location = new System.Drawing.Point(430, 64);
			this.Button_О_Программе.Name = "Button_О_Программе";
			this.Button_О_Программе.Size = new System.Drawing.Size(36, 36);
			this.Button_О_Программе.TabIndex = 4;
			this.Button_О_Программе.UseVisualStyleBackColor = true;
			this.Button_О_Программе.Click += new System.EventHandler(this.Button_О_Программе_Click);
			// 
			// PictureBox_Картинка_Приложения
			// 
			this.PictureBox_Картинка_Приложения.Image = global::Safe.Properties.Resources.Картинка_Приложения_87;
			this.PictureBox_Картинка_Приложения.Location = new System.Drawing.Point(12, 12);
			this.PictureBox_Картинка_Приложения.Name = "PictureBox_Картинка_Приложения";
			this.PictureBox_Картинка_Приложения.Size = new System.Drawing.Size(87, 87);
			this.PictureBox_Картинка_Приложения.TabIndex = 5;
			this.PictureBox_Картинка_Приложения.TabStop = false;
			// 
			// Form_Открыть
			// 
			this.AcceptButton = this.Button_Открыть;
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.Button_Отмена;
			this.ClientSize = new System.Drawing.Size(477, 111);
			this.Controls.Add(this.PictureBox_Картинка_Приложения);
			this.Controls.Add(this.Button_О_Программе);
			this.Controls.Add(this.Button_Открыть);
			this.Controls.Add(this.TextBox_Пароль);
			this.Controls.Add(this.Label_Введите_Пароль);
			this.Controls.Add(this.Button_Отмена);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;
			this.Name = "Form_Открыть";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Открыть Сейф";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_FormClosed);
			((System.ComponentModel.ISupportInitialize)(this.PictureBox_Картинка_Приложения)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label Label_Введите_Пароль;
		private System.Windows.Forms.TextBox TextBox_Пароль;
		private System.Windows.Forms.Button Button_Открыть;
		private System.Windows.Forms.Button Button_Отмена;
		private System.Windows.Forms.Button Button_О_Программе;
		private System.Windows.Forms.PictureBox PictureBox_Картинка_Приложения;
	}
}