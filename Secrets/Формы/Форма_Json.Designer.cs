namespace Секреты
{
	partial class Форма_Json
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
			this.Поле_Json = new System.Windows.Forms.TextBox();
			this.Кнопка_OK = new System.Windows.Forms.Button();
			this.Кнопка_Отмена = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// Поле_Json
			// 
			this.Поле_Json.BackColor = System.Drawing.Color.LightGreen;
			this.Поле_Json.Location = new System.Drawing.Point(10, 8);
			this.Поле_Json.Margin = new System.Windows.Forms.Padding(8);
			this.Поле_Json.MaxLength = 2147483647;
			this.Поле_Json.Multiline = true;
			this.Поле_Json.Name = "Поле_Json";
			this.Поле_Json.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.Поле_Json.Size = new System.Drawing.Size(712, 384);
			this.Поле_Json.TabIndex = 1;
			this.Поле_Json.WordWrap = false;
			// 
			// Кнопка_OK
			// 
			this.Кнопка_OK.Location = new System.Drawing.Point(10, 403);
			this.Кнопка_OK.Name = "Кнопка_OK";
			this.Кнопка_OK.Size = new System.Drawing.Size(155, 32);
			this.Кнопка_OK.TabIndex = 2;
			this.Кнопка_OK.Text = "OK";
			this.Кнопка_OK.UseVisualStyleBackColor = true;
			this.Кнопка_OK.Click += new System.EventHandler(this.Кнопка_OK_Click);
			// 
			// Кнопка_Отмена
			// 
			this.Кнопка_Отмена.Location = new System.Drawing.Point(567, 403);
			this.Кнопка_Отмена.Name = "Кнопка_Отмена";
			this.Кнопка_Отмена.Size = new System.Drawing.Size(155, 32);
			this.Кнопка_Отмена.TabIndex = 3;
			this.Кнопка_Отмена.Text = "Отмена";
			this.Кнопка_Отмена.UseVisualStyleBackColor = true;
			this.Кнопка_Отмена.Click += new System.EventHandler(this.Кнопка_Отмена_Click);
			// 
			// Форма_Json
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(732, 448);
			this.Controls.Add(this.Кнопка_Отмена);
			this.Controls.Add(this.Кнопка_OK);
			this.Controls.Add(this.Поле_Json);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Форма_Json";
			this.Padding = new System.Windows.Forms.Padding(2, 0, 2, 2);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Данные в виде Json";
			this.Load += new System.EventHandler(this.Форма_Json_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox Поле_Json;
		private System.Windows.Forms.Button Кнопка_OK;
		private System.Windows.Forms.Button Кнопка_Отмена;
	}
}