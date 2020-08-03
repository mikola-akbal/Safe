namespace Секреты
{
	partial class Форма_Выбора_Группы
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
			this.Метка_Выбора = new System.Windows.Forms.Label();
			this.Группы = new System.Windows.Forms.TreeView();
			this.Кнопка_OK = new System.Windows.Forms.Button();
			this.Кнопка_Отмена = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// Метка_Выбора
			// 
			this.Метка_Выбора.AutoSize = true;
			this.Метка_Выбора.Location = new System.Drawing.Point(12, 9);
			this.Метка_Выбора.Name = "Метка_Выбора";
			this.Метка_Выбора.Size = new System.Drawing.Size(152, 17);
			this.Метка_Выбора.TabIndex = 0;
			this.Метка_Выбора.Text = "Выберите группу:";
			// 
			// Группы
			// 
			this.Группы.Location = new System.Drawing.Point(15, 29);
			this.Группы.Name = "Группы";
			this.Группы.Size = new System.Drawing.Size(411, 262);
			this.Группы.TabIndex = 1;
			this.Группы.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Группы_KeyPress);
			// 
			// Кнопка_OK
			// 
			this.Кнопка_OK.Location = new System.Drawing.Point(14, 308);
			this.Кнопка_OK.Name = "Кнопка_OK";
			this.Кнопка_OK.Size = new System.Drawing.Size(137, 29);
			this.Кнопка_OK.TabIndex = 2;
			this.Кнопка_OK.Text = "OK";
			this.Кнопка_OK.UseVisualStyleBackColor = true;
			this.Кнопка_OK.Click += new System.EventHandler(this.Кнопка_OK_Click);
			// 
			// Кнопка_Отмена
			// 
			this.Кнопка_Отмена.Location = new System.Drawing.Point(290, 308);
			this.Кнопка_Отмена.Name = "Кнопка_Отмена";
			this.Кнопка_Отмена.Size = new System.Drawing.Size(137, 29);
			this.Кнопка_Отмена.TabIndex = 3;
			this.Кнопка_Отмена.Text = "Отмена";
			this.Кнопка_Отмена.UseVisualStyleBackColor = true;
			this.Кнопка_Отмена.Click += new System.EventHandler(this.Кнопка_Отмена_Click);
			// 
			// Форма_Выбора_Группы
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(442, 352);
			this.Controls.Add(this.Кнопка_Отмена);
			this.Controls.Add(this.Кнопка_OK);
			this.Controls.Add(this.Группы);
			this.Controls.Add(this.Метка_Выбора);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Форма_Выбора_Группы";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Выберите группу";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label Метка_Выбора;
		private System.Windows.Forms.TreeView Группы;
		private System.Windows.Forms.Button Кнопка_OK;
		private System.Windows.Forms.Button Кнопка_Отмена;
	}
}