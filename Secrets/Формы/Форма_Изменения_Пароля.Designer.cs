namespace Секреты
{
	partial class Форма_Изменения_Пароля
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
			this.PreviousLabel = new System.Windows.Forms.Label();
			this.Поле_Текущего_Пароля = new System.Windows.Forms.TextBox();
			this.NewLabel = new System.Windows.Forms.Label();
			this.Поле_Нового_Пароля = new System.Windows.Forms.TextBox();
			this.ConfirmLabel = new System.Windows.Forms.Label();
			this.Поле_Подтверждения = new System.Windows.Forms.TextBox();
			this.Кнопка_Изменить = new System.Windows.Forms.Button();
			this.Кнопка_Отмена = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// PreviousLabel
			// 
			this.PreviousLabel.AutoSize = true;
			this.PreviousLabel.Location = new System.Drawing.Point(12, 9);
			this.PreviousLabel.Name = "PreviousLabel";
			this.PreviousLabel.Size = new System.Drawing.Size(143, 17);
			this.PreviousLabel.TabIndex = 0;
			this.PreviousLabel.Text = "Текущий пароль:";
			// 
			// Поле_Текущего_Пароля
			// 
			this.Поле_Текущего_Пароля.ForeColor = System.Drawing.Color.ForestGreen;
			this.Поле_Текущего_Пароля.Location = new System.Drawing.Point(12, 29);
			this.Поле_Текущего_Пароля.Name = "Поле_Текущего_Пароля";
			this.Поле_Текущего_Пароля.PasswordChar = '●';
			this.Поле_Текущего_Пароля.Size = new System.Drawing.Size(246, 24);
			this.Поле_Текущего_Пароля.TabIndex = 1;
			this.Поле_Текущего_Пароля.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// NewLabel
			// 
			this.NewLabel.AutoSize = true;
			this.NewLabel.Location = new System.Drawing.Point(12, 67);
			this.NewLabel.Name = "NewLabel";
			this.NewLabel.Size = new System.Drawing.Size(125, 17);
			this.NewLabel.TabIndex = 2;
			this.NewLabel.Text = "Новый пароль:";
			// 
			// Поле_Нового_Пароля
			// 
			this.Поле_Нового_Пароля.ForeColor = System.Drawing.Color.Blue;
			this.Поле_Нового_Пароля.Location = new System.Drawing.Point(12, 87);
			this.Поле_Нового_Пароля.Name = "Поле_Нового_Пароля";
			this.Поле_Нового_Пароля.PasswordChar = '●';
			this.Поле_Нового_Пароля.Size = new System.Drawing.Size(246, 24);
			this.Поле_Нового_Пароля.TabIndex = 3;
			this.Поле_Нового_Пароля.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// ConfirmLabel
			// 
			this.ConfirmLabel.AutoSize = true;
			this.ConfirmLabel.Location = new System.Drawing.Point(12, 123);
			this.ConfirmLabel.Name = "ConfirmLabel";
			this.ConfirmLabel.Size = new System.Drawing.Size(134, 17);
			this.ConfirmLabel.TabIndex = 4;
			this.ConfirmLabel.Text = "Подтверждение:";
			// 
			// Поле_Подтверждения
			// 
			this.Поле_Подтверждения.ForeColor = System.Drawing.Color.Blue;
			this.Поле_Подтверждения.Location = new System.Drawing.Point(12, 143);
			this.Поле_Подтверждения.Name = "Поле_Подтверждения";
			this.Поле_Подтверждения.PasswordChar = '●';
			this.Поле_Подтверждения.Size = new System.Drawing.Size(246, 24);
			this.Поле_Подтверждения.TabIndex = 5;
			this.Поле_Подтверждения.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// Кнопка_Изменить
			// 
			this.Кнопка_Изменить.Location = new System.Drawing.Point(12, 182);
			this.Кнопка_Изменить.Name = "Кнопка_Изменить";
			this.Кнопка_Изменить.Size = new System.Drawing.Size(115, 32);
			this.Кнопка_Изменить.TabIndex = 6;
			this.Кнопка_Изменить.Text = "Изменить";
			this.Кнопка_Изменить.UseVisualStyleBackColor = true;
			this.Кнопка_Изменить.Click += new System.EventHandler(this.Кнопка_Изменить_Click);
			// 
			// Кнопка_Отмена
			// 
			this.Кнопка_Отмена.Location = new System.Drawing.Point(143, 182);
			this.Кнопка_Отмена.Name = "Кнопка_Отмена";
			this.Кнопка_Отмена.Size = new System.Drawing.Size(115, 32);
			this.Кнопка_Отмена.TabIndex = 7;
			this.Кнопка_Отмена.Text = "Отмена";
			this.Кнопка_Отмена.UseVisualStyleBackColor = true;
			this.Кнопка_Отмена.Click += new System.EventHandler(this.Кнопка_Отмена_Click);
			// 
			// Форма_Изменения_Пароля
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(273, 228);
			this.Controls.Add(this.Кнопка_Отмена);
			this.Controls.Add(this.Кнопка_Изменить);
			this.Controls.Add(this.Поле_Подтверждения);
			this.Controls.Add(this.ConfirmLabel);
			this.Controls.Add(this.Поле_Нового_Пароля);
			this.Controls.Add(this.NewLabel);
			this.Controls.Add(this.Поле_Текущего_Пароля);
			this.Controls.Add(this.PreviousLabel);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Форма_Изменения_Пароля";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Сменить пароль";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label PreviousLabel;
		private System.Windows.Forms.TextBox Поле_Текущего_Пароля;
		private System.Windows.Forms.Label NewLabel;
		private System.Windows.Forms.TextBox Поле_Нового_Пароля;
		private System.Windows.Forms.Label ConfirmLabel;
		private System.Windows.Forms.TextBox Поле_Подтверждения;
		private System.Windows.Forms.Button Кнопка_Изменить;
		private System.Windows.Forms.Button Кнопка_Отмена;
	}
}