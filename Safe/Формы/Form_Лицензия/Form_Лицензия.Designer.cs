namespace Safe.Формы
{
	partial class Form_Лицензия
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
			Label_Хэш_Компьютера = new Label();
			TextBox_Хэш_Компьютера = new TextBox();
			SuspendLayout();
			// 
			// Label_Хэш_Компьютера
			// 
			Label_Хэш_Компьютера.AutoSize = true;
			Label_Хэш_Компьютера.Location = new Point(12, 9);
			Label_Хэш_Компьютера.Name = "Label_Хэш_Компьютера";
			Label_Хэш_Компьютера.Size = new Size(143, 17);
			Label_Хэш_Компьютера.TabIndex = 0;
			Label_Хэш_Компьютера.Text = "Хэш компьютера:";
			// 
			// TextBox_Хэш_Компьютера
			// 
			TextBox_Хэш_Компьютера.Location = new Point(12, 29);
			TextBox_Хэш_Компьютера.Multiline = true;
			TextBox_Хэш_Компьютера.Name = "TextBox_Хэш_Компьютера";
			TextBox_Хэш_Компьютера.ReadOnly = true;
			TextBox_Хэш_Компьютера.ScrollBars = ScrollBars.Both;
			TextBox_Хэш_Компьютера.Size = new Size(442, 95);
			TextBox_Хэш_Компьютера.TabIndex = 1;
			// 
			// Form_Лицензия
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(466, 399);
			Controls.Add(TextBox_Хэш_Компьютера);
			Controls.Add(Label_Хэш_Компьютера);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_Лицензия";
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Лицензия";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label Label_Хэш_Компьютера;
		private TextBox TextBox_Хэш_Компьютера;
	}
}
