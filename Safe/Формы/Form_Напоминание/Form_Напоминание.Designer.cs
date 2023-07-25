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
			Panel_Напоминание = new Panel();
			ProgressLane_Показ = new global::Формы.ProgressLane();
			Button_OK = new Button();
			Button_Лицензия = new Button();
			Label_Напоминание = new Label();
			Panel_Напоминание.SuspendLayout();
			SuspendLayout();
			// 
			// Panel_Напоминание
			// 
			Panel_Напоминание.BackColor = Color.FromArgb(192, 255, 192);
			Panel_Напоминание.BorderStyle = BorderStyle.FixedSingle;
			Panel_Напоминание.Controls.Add(ProgressLane_Показ);
			Panel_Напоминание.Controls.Add(Button_OK);
			Panel_Напоминание.Controls.Add(Button_Лицензия);
			Panel_Напоминание.Controls.Add(Label_Напоминание);
			Panel_Напоминание.Dock = DockStyle.Fill;
			Panel_Напоминание.Location = new Point(0, 0);
			Panel_Напоминание.Name = "Panel_Напоминание";
			Panel_Напоминание.Size = new Size(326, 177);
			Panel_Напоминание.TabIndex = 4;
			// 
			// ProgressLane_Показ
			// 
			ProgressLane_Показ.Location = new Point(88, 118);
			ProgressLane_Показ.Name = "ProgressLane_Показ";
			ProgressLane_Показ.Size = new Size(148, 34);
			ProgressLane_Показ.TabIndex = 8;
			ProgressLane_Показ.Значение = 0;
			ProgressLane_Показ.Максимум = 100;
			ProgressLane_Показ.Минимум = 0;
			ProgressLane_Показ.Цвет_Границы = Color.FromArgb(173, 173, 173);
			ProgressLane_Показ.Цвет_Полосы = Color.LawnGreen;
			ProgressLane_Показ.Цвет_Фона = Color.FromArgb(225, 225, 225);
			// 
			// Button_OK
			// 
			Button_OK.Location = new Point(87, 117);
			Button_OK.Name = "Button_OK";
			Button_OK.Size = new Size(150, 36);
			Button_OK.TabIndex = 5;
			Button_OK.Text = "OK";
			Button_OK.UseVisualStyleBackColor = true;
			Button_OK.Visible = false;
			Button_OK.Click += Button_OK_Click;
			// 
			// Button_Лицензия
			// 
			Button_Лицензия.Location = new Point(87, 57);
			Button_Лицензия.Name = "Button_Лицензия";
			Button_Лицензия.Size = new Size(150, 36);
			Button_Лицензия.TabIndex = 6;
			Button_Лицензия.Text = "Лицензия";
			Button_Лицензия.UseVisualStyleBackColor = true;
			Button_Лицензия.Click += Button_Лицензия_Click;
			// 
			// Label_Напоминание
			// 
			Label_Напоминание.Location = new Point(12, 20);
			Label_Напоминание.Name = "Label_Напоминание";
			Label_Напоминание.Size = new Size(302, 17);
			Label_Напоминание.TabIndex = 4;
			Label_Напоминание.Text = "Пожалуйста, купите лицензию :)";
			Label_Напоминание.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// Form_Напоминание
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(326, 177);
			ControlBox = false;
			Controls.Add(Panel_Напоминание);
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
			Panel_Напоминание.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private Panel Panel_Напоминание;
		private Button Button_Лицензия;
		private Button Button_OK;
		private Label Label_Напоминание;
		private global::Формы.ProgressLane ProgressLane_Показ;
	}
}