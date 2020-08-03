namespace Секреты
{
	partial class Форма_Имени_Группы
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
			this.Поле_Имени = new System.Windows.Forms.TextBox();
			this.Метка_Имени = new System.Windows.Forms.Label();
			this.Кнопка_OK = new System.Windows.Forms.Button();
			this.Кнопка_Отмена = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// Поле_Имени
			// 
			this.Поле_Имени.Location = new System.Drawing.Point(15, 29);
			this.Поле_Имени.Name = "Поле_Имени";
			this.Поле_Имени.Size = new System.Drawing.Size(370, 24);
			this.Поле_Имени.TabIndex = 0;
			this.Поле_Имени.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Поле_Имени_KeyPress);
			// 
			// Метка_Имени
			// 
			this.Метка_Имени.AutoSize = true;
			this.Метка_Имени.Location = new System.Drawing.Point(12, 9);
			this.Метка_Имени.Name = "Метка_Имени";
			this.Метка_Имени.Size = new System.Drawing.Size(107, 17);
			this.Метка_Имени.TabIndex = 1;
			this.Метка_Имени.Text = "Имя группы:";
			// 
			// Кнопка_OK
			// 
			this.Кнопка_OK.Location = new System.Drawing.Point(15, 68);
			this.Кнопка_OK.Name = "Кнопка_OK";
			this.Кнопка_OK.Size = new System.Drawing.Size(129, 32);
			this.Кнопка_OK.TabIndex = 2;
			this.Кнопка_OK.Text = "OK";
			this.Кнопка_OK.UseVisualStyleBackColor = true;
			this.Кнопка_OK.Click += new System.EventHandler(this.Кнопка_OK_Click);
			// 
			// Кнопка_Отмена
			// 
			this.Кнопка_Отмена.Location = new System.Drawing.Point(256, 68);
			this.Кнопка_Отмена.Name = "Кнопка_Отмена";
			this.Кнопка_Отмена.Size = new System.Drawing.Size(129, 32);
			this.Кнопка_Отмена.TabIndex = 3;
			this.Кнопка_Отмена.Text = "Отмена";
			this.Кнопка_Отмена.UseVisualStyleBackColor = true;
			this.Кнопка_Отмена.Click += new System.EventHandler(this.Кнопка_Отмена_Click);
			// 
			// Форма_Имени_Группы
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(401, 118);
			this.Controls.Add(this.Кнопка_Отмена);
			this.Controls.Add(this.Кнопка_OK);
			this.Controls.Add(this.Метка_Имени);
			this.Controls.Add(this.Поле_Имени);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Форма_Имени_Группы";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Имя группы";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox Поле_Имени;
		private System.Windows.Forms.Label Метка_Имени;
		private System.Windows.Forms.Button Кнопка_OK;
		private System.Windows.Forms.Button Кнопка_Отмена;
	}
}