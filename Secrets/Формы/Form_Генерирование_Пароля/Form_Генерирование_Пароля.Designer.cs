namespace Секреты.Формы
{
	partial class Form_Генерирование_Пароля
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
			this.Button_OK = new System.Windows.Forms.Button();
			this.Button_Отмена = new System.Windows.Forms.Button();
			this.TextBox_Длина = new System.Windows.Forms.TextBox();
			this.Label_Длина = new System.Windows.Forms.Label();
			this.CheckBox_Большие_Латинские = new System.Windows.Forms.CheckBox();
			this.GroupBox_Алфавит = new System.Windows.Forms.GroupBox();
			this.CheckBox_Обратный_Слэш = new System.Windows.Forms.CheckBox();
			this.CheckBox_Одинарная_Кавычка = new System.Windows.Forms.CheckBox();
			this.CheckBox_Двойная_Кавычка = new System.Windows.Forms.CheckBox();
			this.CheckBox_Числа = new System.Windows.Forms.CheckBox();
			this.CheckBox_Специальные = new System.Windows.Forms.CheckBox();
			this.CheckBox_Маленькие_Латинские = new System.Windows.Forms.CheckBox();
			this.CheckBox_Подчёркивание = new System.Windows.Forms.CheckBox();
			this.GroupBox_Алфавит.SuspendLayout();
			this.SuspendLayout();
			// 
			// Button_OK
			// 
			this.Button_OK.Location = new System.Drawing.Point(11, 186);
			this.Button_OK.Name = "Button_OK";
			this.Button_OK.Size = new System.Drawing.Size(117, 36);
			this.Button_OK.TabIndex = 0;
			this.Button_OK.Text = "OK";
			this.Button_OK.UseVisualStyleBackColor = true;
			this.Button_OK.Click += new System.EventHandler(this.Button_OK_Click);
			// 
			// Button_Отмена
			// 
			this.Button_Отмена.Location = new System.Drawing.Point(138, 186);
			this.Button_Отмена.Name = "Button_Отмена";
			this.Button_Отмена.Size = new System.Drawing.Size(117, 36);
			this.Button_Отмена.TabIndex = 1;
			this.Button_Отмена.Text = "Отмена";
			this.Button_Отмена.UseVisualStyleBackColor = true;
			this.Button_Отмена.Click += new System.EventHandler(this.Button_Отмена_Click);
			// 
			// TextBox_Длина
			// 
			this.TextBox_Длина.ForeColor = System.Drawing.Color.Green;
			this.TextBox_Длина.Location = new System.Drawing.Point(144, 12);
			this.TextBox_Длина.Name = "TextBox_Длина";
			this.TextBox_Длина.Size = new System.Drawing.Size(110, 24);
			this.TextBox_Длина.TabIndex = 2;
			this.TextBox_Длина.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.TextBox_Длина.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_Длина_KeyPress);
			// 
			// Label_Длина
			// 
			this.Label_Длина.AutoSize = true;
			this.Label_Длина.Location = new System.Drawing.Point(13, 15);
			this.Label_Длина.Name = "Label_Длина";
			this.Label_Длина.Size = new System.Drawing.Size(125, 17);
			this.Label_Длина.TabIndex = 3;
			this.Label_Длина.Text = "Длина пароля:";
			// 
			// CheckBox_Большие_Латинские
			// 
			this.CheckBox_Большие_Латинские.AutoSize = true;
			this.CheckBox_Большие_Латинские.Location = new System.Drawing.Point(13, 23);
			this.CheckBox_Большие_Латинские.Name = "CheckBox_Большие_Латинские";
			this.CheckBox_Большие_Латинские.Size = new System.Drawing.Size(72, 21);
			this.CheckBox_Большие_Латинские.TabIndex = 5;
			this.CheckBox_Большие_Латинские.Text = "A...Z";
			this.CheckBox_Большие_Латинские.UseVisualStyleBackColor = true;
			// 
			// GroupBox_Алфавит
			// 
			this.GroupBox_Алфавит.Controls.Add(this.CheckBox_Обратный_Слэш);
			this.GroupBox_Алфавит.Controls.Add(this.CheckBox_Одинарная_Кавычка);
			this.GroupBox_Алфавит.Controls.Add(this.CheckBox_Двойная_Кавычка);
			this.GroupBox_Алфавит.Controls.Add(this.CheckBox_Числа);
			this.GroupBox_Алфавит.Controls.Add(this.CheckBox_Специальные);
			this.GroupBox_Алфавит.Controls.Add(this.CheckBox_Маленькие_Латинские);
			this.GroupBox_Алфавит.Controls.Add(this.CheckBox_Подчёркивание);
			this.GroupBox_Алфавит.Controls.Add(this.CheckBox_Большие_Латинские);
			this.GroupBox_Алфавит.Location = new System.Drawing.Point(12, 40);
			this.GroupBox_Алфавит.Name = "GroupBox_Алфавит";
			this.GroupBox_Алфавит.Size = new System.Drawing.Size(242, 136);
			this.GroupBox_Алфавит.TabIndex = 6;
			this.GroupBox_Алфавит.TabStop = false;
			this.GroupBox_Алфавит.Text = "Алфавит";
			// 
			// CheckBox_Обратный_Слэш
			// 
			this.CheckBox_Обратный_Слэш.AutoSize = true;
			this.CheckBox_Обратный_Слэш.Location = new System.Drawing.Point(103, 104);
			this.CheckBox_Обратный_Слэш.Name = "CheckBox_Обратный_Слэш";
			this.CheckBox_Обратный_Слэш.Size = new System.Drawing.Size(36, 21);
			this.CheckBox_Обратный_Слэш.TabIndex = 13;
			this.CheckBox_Обратный_Слэш.Text = "\\";
			this.CheckBox_Обратный_Слэш.UseVisualStyleBackColor = true;
			// 
			// CheckBox_Одинарная_Кавычка
			// 
			this.CheckBox_Одинарная_Кавычка.AutoSize = true;
			this.CheckBox_Одинарная_Кавычка.Location = new System.Drawing.Point(103, 77);
			this.CheckBox_Одинарная_Кавычка.Name = "CheckBox_Одинарная_Кавычка";
			this.CheckBox_Одинарная_Кавычка.Size = new System.Drawing.Size(36, 21);
			this.CheckBox_Одинарная_Кавычка.TabIndex = 12;
			this.CheckBox_Одинарная_Кавычка.Text = "\'";
			this.CheckBox_Одинарная_Кавычка.UseVisualStyleBackColor = true;
			// 
			// CheckBox_Двойная_Кавычка
			// 
			this.CheckBox_Двойная_Кавычка.AutoSize = true;
			this.CheckBox_Двойная_Кавычка.Location = new System.Drawing.Point(103, 50);
			this.CheckBox_Двойная_Кавычка.Name = "CheckBox_Двойная_Кавычка";
			this.CheckBox_Двойная_Кавычка.Size = new System.Drawing.Size(36, 21);
			this.CheckBox_Двойная_Кавычка.TabIndex = 11;
			this.CheckBox_Двойная_Кавычка.Text = "\"";
			this.CheckBox_Двойная_Кавычка.UseVisualStyleBackColor = true;
			// 
			// CheckBox_Числа
			// 
			this.CheckBox_Числа.AutoSize = true;
			this.CheckBox_Числа.Location = new System.Drawing.Point(13, 77);
			this.CheckBox_Числа.Name = "CheckBox_Числа";
			this.CheckBox_Числа.Size = new System.Drawing.Size(72, 21);
			this.CheckBox_Числа.TabIndex = 9;
			this.CheckBox_Числа.Text = "0...9";
			this.CheckBox_Числа.UseVisualStyleBackColor = true;
			// 
			// CheckBox_Специальные
			// 
			this.CheckBox_Специальные.AutoSize = true;
			this.CheckBox_Специальные.Location = new System.Drawing.Point(103, 23);
			this.CheckBox_Специальные.Name = "CheckBox_Специальные";
			this.CheckBox_Специальные.Size = new System.Drawing.Size(135, 21);
			this.CheckBox_Специальные.TabIndex = 8;
			this.CheckBox_Специальные.Text = "!@#$...&&*()+";
			this.CheckBox_Специальные.UseVisualStyleBackColor = true;
			// 
			// CheckBox_Маленькие_Латинские
			// 
			this.CheckBox_Маленькие_Латинские.AutoSize = true;
			this.CheckBox_Маленькие_Латинские.Location = new System.Drawing.Point(13, 50);
			this.CheckBox_Маленькие_Латинские.Name = "CheckBox_Маленькие_Латинские";
			this.CheckBox_Маленькие_Латинские.Size = new System.Drawing.Size(72, 21);
			this.CheckBox_Маленькие_Латинские.TabIndex = 7;
			this.CheckBox_Маленькие_Латинские.Text = "a...z";
			this.CheckBox_Маленькие_Латинские.UseVisualStyleBackColor = true;
			// 
			// CheckBox_Подчёркивание
			// 
			this.CheckBox_Подчёркивание.AutoSize = true;
			this.CheckBox_Подчёркивание.Location = new System.Drawing.Point(13, 104);
			this.CheckBox_Подчёркивание.Name = "CheckBox_Подчёркивание";
			this.CheckBox_Подчёркивание.Size = new System.Drawing.Size(36, 21);
			this.CheckBox_Подчёркивание.TabIndex = 6;
			this.CheckBox_Подчёркивание.Text = "_";
			this.CheckBox_Подчёркивание.UseVisualStyleBackColor = true;
			// 
			// Form_Генерирование_Пароля
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(266, 233);
			this.Controls.Add(this.GroupBox_Алфавит);
			this.Controls.Add(this.Label_Длина);
			this.Controls.Add(this.TextBox_Длина);
			this.Controls.Add(this.Button_Отмена);
			this.Controls.Add(this.Button_OK);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Form_Генерирование_Пароля";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Генерирование пароля";
			this.GroupBox_Алфавит.ResumeLayout(false);
			this.GroupBox_Алфавит.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button Button_OK;
		private System.Windows.Forms.Button Button_Отмена;
		private System.Windows.Forms.TextBox TextBox_Длина;
		private System.Windows.Forms.Label Label_Длина;
		private System.Windows.Forms.CheckBox CheckBox_Большие_Латинские;
		private System.Windows.Forms.GroupBox GroupBox_Алфавит;
		private System.Windows.Forms.CheckBox CheckBox_Числа;
		private System.Windows.Forms.CheckBox CheckBox_Специальные;
		private System.Windows.Forms.CheckBox CheckBox_Маленькие_Латинские;
		private System.Windows.Forms.CheckBox CheckBox_Подчёркивание;
		private System.Windows.Forms.CheckBox CheckBox_Обратный_Слэш;
		private System.Windows.Forms.CheckBox CheckBox_Одинарная_Кавычка;
		private System.Windows.Forms.CheckBox CheckBox_Двойная_Кавычка;
	}
}