namespace Safe.Формы
{
	partial class Form_Напоминание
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
			Label_Напоминание = new Label();
			Button_OK = new Button();
			Label_Время = new Label();
			Button_Лицензия = new Button();
			SuspendLayout();
			// 
			// Label_Напоминание
			// 
			Label_Напоминание.AutoSize = true;
			Label_Напоминание.Location = new Point(23, 19);
			Label_Напоминание.Name = "Label_Напоминание";
			Label_Напоминание.Size = new Size(251, 17);
			Label_Напоминание.TabIndex = 0;
			Label_Напоминание.Text = "Пожалуйста, купите лицензию";
			// 
			// Button_OK
			// 
			Button_OK.Enabled = false;
			Button_OK.Location = new Point(67, 191);
			Button_OK.Name = "Button_OK";
			Button_OK.Size = new Size(150, 36);
			Button_OK.TabIndex = 1;
			Button_OK.Text = "OK";
			Button_OK.UseVisualStyleBackColor = true;
			Button_OK.Click += Button_OK_Click;
			// 
			// Label_Время
			// 
			Label_Время.AutoSize = true;
			Label_Время.Location = new Point(128, 153);
			Label_Время.Name = "Label_Время";
			Label_Время.Size = new Size(35, 17);
			Label_Время.TabIndex = 2;
			Label_Время.Text = "000";
			// 
			// Button_Лицензия
			// 
			Button_Лицензия.Location = new Point(67, 51);
			Button_Лицензия.Name = "Button_Лицензия";
			Button_Лицензия.Size = new Size(150, 36);
			Button_Лицензия.TabIndex = 3;
			Button_Лицензия.Text = "Лицензия";
			Button_Лицензия.UseVisualStyleBackColor = true;
			Button_Лицензия.Click += Button_Лицензия_Click;
			// 
			// Form_Напоминание
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(302, 253);
			ControlBox = false;
			Controls.Add(Button_Лицензия);
			Controls.Add(Label_Время);
			Controls.Add(Button_OK);
			Controls.Add(Label_Напоминание);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.None;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_Напоминание";
			ShowIcon = false;
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterParent;
			FormClosing += Form_Напоминание_FormClosing;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label Label_Напоминание;
		private Button Button_OK;
		private Label Label_Время;
		private Button Button_Лицензия;
	}
}