namespace Секреты
{
	partial class Форма_Генерирования_Пароля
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
			this.Кнопка_OK = new System.Windows.Forms.Button();
			this.Кнопка_Закрыть = new System.Windows.Forms.Button();
			this.Поле_Длины = new System.Windows.Forms.TextBox();
			this.Метка_Длины = new System.Windows.Forms.Label();
			this.Метка_Символы = new System.Windows.Forms.Label();
			this.Флажок_Большие_Латинские = new System.Windows.Forms.CheckBox();
			this.Группа_Символов = new System.Windows.Forms.GroupBox();
			this.Флажок_Обратный_Слэш = new System.Windows.Forms.CheckBox();
			this.Флажок_Одинарная_Кавычка = new System.Windows.Forms.CheckBox();
			this.Флажок_Двойная_Кавычка = new System.Windows.Forms.CheckBox();
			this.Поле_Пароля = new System.Windows.Forms.TextBox();
			this.Флажок_Числа = new System.Windows.Forms.CheckBox();
			this.Флажок_Специальные = new System.Windows.Forms.CheckBox();
			this.Флажок_Маленькие_Латинские = new System.Windows.Forms.CheckBox();
			this.Флажок_Подчёркивание = new System.Windows.Forms.CheckBox();
			this.Группа_Символов.SuspendLayout();
			this.SuspendLayout();
			// 
			// Кнопка_OK
			// 
			this.Кнопка_OK.Location = new System.Drawing.Point(14, 191);
			this.Кнопка_OK.Name = "Кнопка_OK";
			this.Кнопка_OK.Size = new System.Drawing.Size(117, 30);
			this.Кнопка_OK.TabIndex = 0;
			this.Кнопка_OK.Text = "OK";
			this.Кнопка_OK.UseVisualStyleBackColor = true;
			this.Кнопка_OK.Click += new System.EventHandler(this.Кнопка_OK_Click);
			// 
			// Кнопка_Закрыть
			// 
			this.Кнопка_Закрыть.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.Кнопка_Закрыть.Location = new System.Drawing.Point(144, 191);
			this.Кнопка_Закрыть.Name = "Кнопка_Закрыть";
			this.Кнопка_Закрыть.Size = new System.Drawing.Size(117, 30);
			this.Кнопка_Закрыть.TabIndex = 1;
			this.Кнопка_Закрыть.Text = "Отмена";
			this.Кнопка_Закрыть.UseVisualStyleBackColor = true;
			// 
			// Поле_Длины
			// 
			this.Поле_Длины.ForeColor = System.Drawing.Color.Green;
			this.Поле_Длины.Location = new System.Drawing.Point(80, 12);
			this.Поле_Длины.Name = "Поле_Длины";
			this.Поле_Длины.Size = new System.Drawing.Size(94, 24);
			this.Поле_Длины.TabIndex = 2;
			this.Поле_Длины.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.Поле_Длины.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Поле_Длины_KeyPress);
			// 
			// Метка_Длины
			// 
			this.Метка_Длины.AutoSize = true;
			this.Метка_Длины.Location = new System.Drawing.Point(12, 15);
			this.Метка_Длины.Name = "Метка_Длины";
			this.Метка_Длины.Size = new System.Drawing.Size(62, 17);
			this.Метка_Длины.TabIndex = 3;
			this.Метка_Длины.Text = "Длина:";
			// 
			// Метка_Символы
			// 
			this.Метка_Символы.AutoSize = true;
			this.Метка_Символы.Location = new System.Drawing.Point(180, 15);
			this.Метка_Символы.Name = "Метка_Символы";
			this.Метка_Символы.Size = new System.Drawing.Size(80, 17);
			this.Метка_Символы.TabIndex = 4;
			this.Метка_Символы.Text = "символов";
			// 
			// Флажок_Большие_Латинские
			// 
			this.Флажок_Большие_Латинские.AutoSize = true;
			this.Флажок_Большие_Латинские.Location = new System.Drawing.Point(14, 23);
			this.Флажок_Большие_Латинские.Name = "Флажок_Большие_Латинские";
			this.Флажок_Большие_Латинские.Size = new System.Drawing.Size(72, 21);
			this.Флажок_Большие_Латинские.TabIndex = 5;
			this.Флажок_Большие_Латинские.Text = "A...Z";
			this.Флажок_Большие_Латинские.UseVisualStyleBackColor = true;
			// 
			// Группа_Символов
			// 
			this.Группа_Символов.Controls.Add(this.Флажок_Обратный_Слэш);
			this.Группа_Символов.Controls.Add(this.Флажок_Одинарная_Кавычка);
			this.Группа_Символов.Controls.Add(this.Флажок_Двойная_Кавычка);
			this.Группа_Символов.Controls.Add(this.Поле_Пароля);
			this.Группа_Символов.Controls.Add(this.Флажок_Числа);
			this.Группа_Символов.Controls.Add(this.Флажок_Специальные);
			this.Группа_Символов.Controls.Add(this.Флажок_Маленькие_Латинские);
			this.Группа_Символов.Controls.Add(this.Флажок_Подчёркивание);
			this.Группа_Символов.Controls.Add(this.Флажок_Большие_Латинские);
			this.Группа_Символов.Location = new System.Drawing.Point(15, 42);
			this.Группа_Символов.Name = "Группа_Символов";
			this.Группа_Символов.Size = new System.Drawing.Size(245, 136);
			this.Группа_Символов.TabIndex = 6;
			this.Группа_Символов.TabStop = false;
			this.Группа_Символов.Text = "Символы";
			// 
			// Флажок_Обратный_Слэш
			// 
			this.Флажок_Обратный_Слэш.AutoSize = true;
			this.Флажок_Обратный_Слэш.Location = new System.Drawing.Point(104, 104);
			this.Флажок_Обратный_Слэш.Name = "Флажок_Обратный_Слэш";
			this.Флажок_Обратный_Слэш.Size = new System.Drawing.Size(36, 21);
			this.Флажок_Обратный_Слэш.TabIndex = 13;
			this.Флажок_Обратный_Слэш.Text = "\\";
			this.Флажок_Обратный_Слэш.UseVisualStyleBackColor = true;
			// 
			// Флажок_Одинарная_Кавычка
			// 
			this.Флажок_Одинарная_Кавычка.AutoSize = true;
			this.Флажок_Одинарная_Кавычка.Location = new System.Drawing.Point(104, 77);
			this.Флажок_Одинарная_Кавычка.Name = "Флажок_Одинарная_Кавычка";
			this.Флажок_Одинарная_Кавычка.Size = new System.Drawing.Size(36, 21);
			this.Флажок_Одинарная_Кавычка.TabIndex = 12;
			this.Флажок_Одинарная_Кавычка.Text = "\'";
			this.Флажок_Одинарная_Кавычка.UseVisualStyleBackColor = true;
			// 
			// Флажок_Двойная_Кавычка
			// 
			this.Флажок_Двойная_Кавычка.AutoSize = true;
			this.Флажок_Двойная_Кавычка.Location = new System.Drawing.Point(104, 50);
			this.Флажок_Двойная_Кавычка.Name = "Флажок_Двойная_Кавычка";
			this.Флажок_Двойная_Кавычка.Size = new System.Drawing.Size(36, 21);
			this.Флажок_Двойная_Кавычка.TabIndex = 11;
			this.Флажок_Двойная_Кавычка.Text = "\"";
			this.Флажок_Двойная_Кавычка.UseVisualStyleBackColor = true;
			// 
			// Поле_Пароля
			// 
			this.Поле_Пароля.Location = new System.Drawing.Point(168, 61);
			this.Поле_Пароля.Name = "Поле_Пароля";
			this.Поле_Пароля.ReadOnly = true;
			this.Поле_Пароля.Size = new System.Drawing.Size(140, 24);
			this.Поле_Пароля.TabIndex = 10;
			this.Поле_Пароля.Text = "Скрытый пароль";
			this.Поле_Пароля.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.Поле_Пароля.Visible = false;
			// 
			// Флажок_Числа
			// 
			this.Флажок_Числа.AutoSize = true;
			this.Флажок_Числа.Location = new System.Drawing.Point(14, 77);
			this.Флажок_Числа.Name = "Флажок_Числа";
			this.Флажок_Числа.Size = new System.Drawing.Size(72, 21);
			this.Флажок_Числа.TabIndex = 9;
			this.Флажок_Числа.Text = "0...9";
			this.Флажок_Числа.UseVisualStyleBackColor = true;
			// 
			// Флажок_Специальные
			// 
			this.Флажок_Специальные.AutoSize = true;
			this.Флажок_Специальные.Location = new System.Drawing.Point(104, 23);
			this.Флажок_Специальные.Name = "Флажок_Специальные";
			this.Флажок_Специальные.Size = new System.Drawing.Size(135, 21);
			this.Флажок_Специальные.TabIndex = 8;
			this.Флажок_Специальные.Text = "!@#$...&&*()+";
			this.Флажок_Специальные.UseVisualStyleBackColor = true;
			// 
			// Флажок_Маленькие_Латинские
			// 
			this.Флажок_Маленькие_Латинские.AutoSize = true;
			this.Флажок_Маленькие_Латинские.Location = new System.Drawing.Point(14, 50);
			this.Флажок_Маленькие_Латинские.Name = "Флажок_Маленькие_Латинские";
			this.Флажок_Маленькие_Латинские.Size = new System.Drawing.Size(72, 21);
			this.Флажок_Маленькие_Латинские.TabIndex = 7;
			this.Флажок_Маленькие_Латинские.Text = "a...z";
			this.Флажок_Маленькие_Латинские.UseVisualStyleBackColor = true;
			// 
			// Флажок_Подчёркивание
			// 
			this.Флажок_Подчёркивание.AutoSize = true;
			this.Флажок_Подчёркивание.Location = new System.Drawing.Point(14, 104);
			this.Флажок_Подчёркивание.Name = "Флажок_Подчёркивание";
			this.Флажок_Подчёркивание.Size = new System.Drawing.Size(36, 21);
			this.Флажок_Подчёркивание.TabIndex = 6;
			this.Флажок_Подчёркивание.Text = "_";
			this.Флажок_Подчёркивание.UseVisualStyleBackColor = true;
			// 
			// Форма_Генерирования_Пароля
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(275, 235);
			this.Controls.Add(this.Группа_Символов);
			this.Controls.Add(this.Метка_Символы);
			this.Controls.Add(this.Метка_Длины);
			this.Controls.Add(this.Поле_Длины);
			this.Controls.Add(this.Кнопка_Закрыть);
			this.Controls.Add(this.Кнопка_OK);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Форма_Генерирования_Пароля";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Генерирование пароля";
			this.Группа_Символов.ResumeLayout(false);
			this.Группа_Символов.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Button Кнопка_OK;
		private System.Windows.Forms.Button Кнопка_Закрыть;
		private System.Windows.Forms.TextBox Поле_Длины;
		private System.Windows.Forms.Label Метка_Длины;
		private System.Windows.Forms.Label Метка_Символы;
		private System.Windows.Forms.CheckBox Флажок_Большие_Латинские;
		private System.Windows.Forms.GroupBox Группа_Символов;
		private System.Windows.Forms.CheckBox Флажок_Числа;
		private System.Windows.Forms.CheckBox Флажок_Специальные;
		private System.Windows.Forms.CheckBox Флажок_Маленькие_Латинские;
		private System.Windows.Forms.CheckBox Флажок_Подчёркивание;
		public System.Windows.Forms.TextBox Поле_Пароля;
		private System.Windows.Forms.CheckBox Флажок_Обратный_Слэш;
		private System.Windows.Forms.CheckBox Флажок_Одинарная_Кавычка;
		private System.Windows.Forms.CheckBox Флажок_Двойная_Кавычка;
	}
}