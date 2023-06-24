namespace Секреты.Формы
{
	partial class Form_Свойства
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
			this.Label_Размер_Хранилища = new System.Windows.Forms.Label();
			this.Panel_Свойства = new System.Windows.Forms.Panel();
			this.TextBox_Размер_Хранилища = new System.Windows.Forms.TextBox();
			this.Panel_Свойства.SuspendLayout();
			this.SuspendLayout();
			// 
			// Button_OK
			// 
			this.Button_OK.Location = new System.Drawing.Point(208, 316);
			this.Button_OK.Name = "Button_OK";
			this.Button_OK.Size = new System.Drawing.Size(142, 36);
			this.Button_OK.TabIndex = 0;
			this.Button_OK.Text = "OK";
			this.Button_OK.UseVisualStyleBackColor = true;
			this.Button_OK.Click += new System.EventHandler(this.Button_OK_Click);
			// 
			// Label_Размер_Хранилища
			// 
			this.Label_Размер_Хранилища.AutoSize = true;
			this.Label_Размер_Хранилища.Location = new System.Drawing.Point(17, 16);
			this.Label_Размер_Хранилища.Name = "Label_Размер_Хранилища";
			this.Label_Размер_Хранилища.Size = new System.Drawing.Size(161, 17);
			this.Label_Размер_Хранилища.TabIndex = 1;
			this.Label_Размер_Хранилища.Text = "Размер хранилища:";
			// 
			// Panel_Свойства
			// 
			this.Panel_Свойства.AutoScroll = true;
			this.Panel_Свойства.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.Panel_Свойства.Controls.Add(this.TextBox_Размер_Хранилища);
			this.Panel_Свойства.Controls.Add(this.Label_Размер_Хранилища);
			this.Panel_Свойства.Location = new System.Drawing.Point(12, 12);
			this.Panel_Свойства.Name = "Panel_Свойства";
			this.Panel_Свойства.Size = new System.Drawing.Size(489, 221);
			this.Panel_Свойства.TabIndex = 2;
			// 
			// TextBox_Размер_Хранилища
			// 
			this.TextBox_Размер_Хранилища.Location = new System.Drawing.Point(184, 13);
			this.TextBox_Размер_Хранилища.Name = "TextBox_Размер_Хранилища";
			this.TextBox_Размер_Хранилища.ReadOnly = true;
			this.TextBox_Размер_Хранилища.Size = new System.Drawing.Size(153, 24);
			this.TextBox_Размер_Хранилища.TabIndex = 2;
			this.TextBox_Размер_Хранилища.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// Form_Свойства
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(558, 377);
			this.Controls.Add(this.Panel_Свойства);
			this.Controls.Add(this.Button_OK);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "Form_Свойства";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Свойства";
			this.Panel_Свойства.ResumeLayout(false);
			this.Panel_Свойства.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button Button_OK;
		private System.Windows.Forms.Label Label_Размер_Хранилища;
		private System.Windows.Forms.Panel Panel_Свойства;
		private System.Windows.Forms.TextBox TextBox_Размер_Хранилища;
	}
}