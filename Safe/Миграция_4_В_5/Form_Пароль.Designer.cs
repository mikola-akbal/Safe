namespace Сейф
{
	public
	static
	partial
	class
	Миграция_4_В_5
	{
		partial class Form_Пароль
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
				this.label1 = new System.Windows.Forms.Label();
				this.TextBox_Пароль = new System.Windows.Forms.TextBox();
				this.Button_OK = new System.Windows.Forms.Button();
				this.Button_Отмена = new System.Windows.Forms.Button();
				this.SuspendLayout();
				// 
				// label1
				// 
				this.label1.AutoSize = true;
				this.label1.Location = new System.Drawing.Point(12, 9);
				this.label1.Name = "label1";
				this.label1.Size = new System.Drawing.Size(143, 17);
				this.label1.TabIndex = 0;
				this.label1.Text = "Введите пароль:";
				// 
				// TextBox_Пароль
				// 
				this.TextBox_Пароль.Location = new System.Drawing.Point(15, 29);
				this.TextBox_Пароль.Name = "TextBox_Пароль";
				this.TextBox_Пароль.PasswordChar = '●';
				this.TextBox_Пароль.Size = new System.Drawing.Size(340, 24);
				this.TextBox_Пароль.TabIndex = 1;
				this.TextBox_Пароль.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
				// 
				// Button_OK
				// 
				this.Button_OK.Location = new System.Drawing.Point(15, 89);
				this.Button_OK.Name = "Button_OK";
				this.Button_OK.Size = new System.Drawing.Size(161, 36);
				this.Button_OK.TabIndex = 2;
				this.Button_OK.Text = "OK";
				this.Button_OK.UseVisualStyleBackColor = true;
				this.Button_OK.Click += new System.EventHandler(this.Button_OK_Click);
				// 
				// Button_Отмена
				// 
				this.Button_Отмена.Location = new System.Drawing.Point(194, 89);
				this.Button_Отмена.Name = "Button_Отмена";
				this.Button_Отмена.Size = new System.Drawing.Size(161, 36);
				this.Button_Отмена.TabIndex = 3;
				this.Button_Отмена.Text = "Отмена";
				this.Button_Отмена.UseVisualStyleBackColor = true;
				this.Button_Отмена.Click += new System.EventHandler(this.Button_Отмена_Click);
				// 
				// Form_Пароль
				// 
				this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
				this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
				this.ClientSize = new System.Drawing.Size(371, 140);
				this.Controls.Add(this.Button_Отмена);
				this.Controls.Add(this.Button_OK);
				this.Controls.Add(this.TextBox_Пароль);
				this.Controls.Add(this.label1);
				this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
				this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
				this.Name = "Form_Пароль";
				this.Text = "Пароль Секретов версии 4";
				this.ResumeLayout(false);
				this.PerformLayout();

			}

			#endregion

			private System.Windows.Forms.Label label1;
			public System.Windows.Forms.TextBox TextBox_Пароль;
			private System.Windows.Forms.Button Button_OK;
			private System.Windows.Forms.Button Button_Отмена;
		}
	}
}