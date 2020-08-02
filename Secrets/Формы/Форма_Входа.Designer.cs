namespace Секреты
{
	partial class Форма_Входа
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Форма_Входа));
			this.EnterМетка_Пароля = new System.Windows.Forms.Label();
			this.Поле_Пароля = new System.Windows.Forms.TextBox();
			this.Кнопка_Войти = new System.Windows.Forms.Button();
			this.Кнопка_Закрыть = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// EnterМетка_Пароля
			// 
			this.EnterМетка_Пароля.AutoSize = true;
			this.EnterМетка_Пароля.Location = new System.Drawing.Point(12, 9);
			this.EnterМетка_Пароля.Name = "EnterМетка_Пароля";
			this.EnterМетка_Пароля.Size = new System.Drawing.Size(143, 17);
			this.EnterМетка_Пароля.TabIndex = 0;
			this.EnterМетка_Пароля.Text = "Введите пароль:";
			// 
			// Поле_Пароля
			// 
			this.Поле_Пароля.ForeColor = System.Drawing.Color.Navy;
			this.Поле_Пароля.Location = new System.Drawing.Point(12, 29);
			this.Поле_Пароля.Name = "Поле_Пароля";
			this.Поле_Пароля.PasswordChar = '●';
			this.Поле_Пароля.Size = new System.Drawing.Size(236, 24);
			this.Поле_Пароля.TabIndex = 1;
			this.Поле_Пароля.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// Кнопка_Войти
			// 
			this.Кнопка_Войти.Location = new System.Drawing.Point(12, 66);
			this.Кнопка_Войти.Name = "Кнопка_Войти";
			this.Кнопка_Войти.Size = new System.Drawing.Size(112, 32);
			this.Кнопка_Войти.TabIndex = 2;
			this.Кнопка_Войти.Text = "Войти";
			this.Кнопка_Войти.UseVisualStyleBackColor = true;
			this.Кнопка_Войти.Click += new System.EventHandler(this.Кнопка_Войти_Click);
			// 
			// Кнопка_Закрыть
			// 
			this.Кнопка_Закрыть.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.Кнопка_Закрыть.Location = new System.Drawing.Point(136, 66);
			this.Кнопка_Закрыть.Name = "Кнопка_Закрыть";
			this.Кнопка_Закрыть.Size = new System.Drawing.Size(112, 32);
			this.Кнопка_Закрыть.TabIndex = 3;
			this.Кнопка_Закрыть.Text = "Закрыть";
			this.Кнопка_Закрыть.UseVisualStyleBackColor = true;
			this.Кнопка_Закрыть.Click += new System.EventHandler(this.Кнопка_Закрыть_Click);
			// 
			// Форма_Входа
			// 
			this.AcceptButton = this.Кнопка_Войти;
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.Кнопка_Закрыть;
			this.ClientSize = new System.Drawing.Size(261, 111);
			this.Controls.Add(this.Кнопка_Войти);
			this.Controls.Add(this.Поле_Пароля);
			this.Controls.Add(this.EnterМетка_Пароля);
			this.Controls.Add(this.Кнопка_Закрыть);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.Name = "Форма_Входа";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Вход";
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Форма_Входа_FormClosed);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label EnterМетка_Пароля;
		private System.Windows.Forms.TextBox Поле_Пароля;
		private System.Windows.Forms.Button Кнопка_Войти;
		private System.Windows.Forms.Button Кнопка_Закрыть;
	}
}