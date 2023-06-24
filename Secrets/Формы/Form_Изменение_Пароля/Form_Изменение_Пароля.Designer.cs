namespace Секреты.Формы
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
			this.Label_Текущий_Пароль = new System.Windows.Forms.Label();
			this.TextBox_Текущий_Пароль = new System.Windows.Forms.TextBox();
			this.Label_Новый_Пароль = new System.Windows.Forms.Label();
			this.TextBox_Новый_Пароль = new System.Windows.Forms.TextBox();
			this.Label_Подтверждение = new System.Windows.Forms.Label();
			this.TextBox_Подтверждение = new System.Windows.Forms.TextBox();
			this.Button_Изменить = new System.Windows.Forms.Button();
			this.Button_Отмена = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// Label_Текущий_Пароль
			// 
			this.Label_Текущий_Пароль.AutoSize = true;
			this.Label_Текущий_Пароль.Location = new System.Drawing.Point(12, 9);
			this.Label_Текущий_Пароль.Name = "Label_Текущий_Пароль";
			this.Label_Текущий_Пароль.Size = new System.Drawing.Size(143, 17);
			this.Label_Текущий_Пароль.TabIndex = 0;
			this.Label_Текущий_Пароль.Text = "Текущий пароль:";
			// 
			// TextBox_Текущий_Пароль
			// 
			this.TextBox_Текущий_Пароль.ForeColor = System.Drawing.Color.ForestGreen;
			this.TextBox_Текущий_Пароль.Location = new System.Drawing.Point(12, 29);
			this.TextBox_Текущий_Пароль.Name = "TextBox_Текущий_Пароль";
			this.TextBox_Текущий_Пароль.PasswordChar = '●';
			this.TextBox_Текущий_Пароль.Size = new System.Drawing.Size(377, 24);
			this.TextBox_Текущий_Пароль.TabIndex = 1;
			this.TextBox_Текущий_Пароль.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// Label_Новый_Пароль
			// 
			this.Label_Новый_Пароль.AutoSize = true;
			this.Label_Новый_Пароль.Location = new System.Drawing.Point(12, 109);
			this.Label_Новый_Пароль.Name = "Label_Новый_Пароль";
			this.Label_Новый_Пароль.Size = new System.Drawing.Size(125, 17);
			this.Label_Новый_Пароль.TabIndex = 2;
			this.Label_Новый_Пароль.Text = "Новый пароль:";
			// 
			// TextBox_Новый_Пароль
			// 
			this.TextBox_Новый_Пароль.ForeColor = System.Drawing.Color.Blue;
			this.TextBox_Новый_Пароль.Location = new System.Drawing.Point(12, 129);
			this.TextBox_Новый_Пароль.Name = "TextBox_Новый_Пароль";
			this.TextBox_Новый_Пароль.PasswordChar = '●';
			this.TextBox_Новый_Пароль.Size = new System.Drawing.Size(377, 24);
			this.TextBox_Новый_Пароль.TabIndex = 3;
			this.TextBox_Новый_Пароль.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// Label_Подтверждение
			// 
			this.Label_Подтверждение.AutoSize = true;
			this.Label_Подтверждение.Location = new System.Drawing.Point(12, 165);
			this.Label_Подтверждение.Name = "Label_Подтверждение";
			this.Label_Подтверждение.Size = new System.Drawing.Size(134, 17);
			this.Label_Подтверждение.TabIndex = 4;
			this.Label_Подтверждение.Text = "Подтверждение:";
			// 
			// TextBox_Подтверждение
			// 
			this.TextBox_Подтверждение.ForeColor = System.Drawing.Color.Blue;
			this.TextBox_Подтверждение.Location = new System.Drawing.Point(12, 185);
			this.TextBox_Подтверждение.Name = "TextBox_Подтверждение";
			this.TextBox_Подтверждение.PasswordChar = '●';
			this.TextBox_Подтверждение.Size = new System.Drawing.Size(377, 24);
			this.TextBox_Подтверждение.TabIndex = 5;
			this.TextBox_Подтверждение.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// Button_Изменить
			// 
			this.Button_Изменить.ForeColor = System.Drawing.Color.Blue;
			this.Button_Изменить.Location = new System.Drawing.Point(11, 220);
			this.Button_Изменить.Name = "Button_Изменить";
			this.Button_Изменить.Size = new System.Drawing.Size(134, 32);
			this.Button_Изменить.TabIndex = 6;
			this.Button_Изменить.Text = "Изменить";
			this.Button_Изменить.UseVisualStyleBackColor = true;
			this.Button_Изменить.Click += new System.EventHandler(this.Button_Изменить_Click);
			// 
			// Button_Отмена
			// 
			this.Button_Отмена.Location = new System.Drawing.Point(256, 220);
			this.Button_Отмена.Name = "Button_Отмена";
			this.Button_Отмена.Size = new System.Drawing.Size(134, 32);
			this.Button_Отмена.TabIndex = 7;
			this.Button_Отмена.Text = "Отмена";
			this.Button_Отмена.UseVisualStyleBackColor = true;
			this.Button_Отмена.Click += new System.EventHandler(this.Button_Отмена_Click);
			// 
			// Form_Изменение_Пароля
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(401, 263);
			this.Controls.Add(this.Button_Отмена);
			this.Controls.Add(this.Button_Изменить);
			this.Controls.Add(this.TextBox_Подтверждение);
			this.Controls.Add(this.Label_Подтверждение);
			this.Controls.Add(this.TextBox_Новый_Пароль);
			this.Controls.Add(this.Label_Новый_Пароль);
			this.Controls.Add(this.TextBox_Текущий_Пароль);
			this.Controls.Add(this.Label_Текущий_Пароль);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Form_Изменение_Пароля";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Изменение пароля";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label Label_Текущий_Пароль;
		private System.Windows.Forms.TextBox TextBox_Текущий_Пароль;
		private System.Windows.Forms.Label Label_Новый_Пароль;
		private System.Windows.Forms.TextBox TextBox_Новый_Пароль;
		private System.Windows.Forms.Label Label_Подтверждение;
		private System.Windows.Forms.TextBox TextBox_Подтверждение;
		private System.Windows.Forms.Button Button_Изменить;
		private System.Windows.Forms.Button Button_Отмена;
	}
}