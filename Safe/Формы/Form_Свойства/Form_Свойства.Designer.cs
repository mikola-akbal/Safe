namespace Safe.Формы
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
			Button_OK = new Button();
			DataGridView_Свойства = new DataGridView();
			Column_Метрика = new DataGridViewTextBoxColumn();
			Column_Значение = new DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)DataGridView_Свойства).BeginInit();
			SuspendLayout();
			// 
			// Button_OK
			// 
			Button_OK.Location = new Point(205, 270);
			Button_OK.Name = "Button_OK";
			Button_OK.Size = new Size(142, 36);
			Button_OK.TabIndex = 0;
			Button_OK.Text = "OK";
			Button_OK.UseVisualStyleBackColor = true;
			Button_OK.Click += Button_OK_Click;
			// 
			// DataGridView_Свойства
			// 
			DataGridView_Свойства.AllowUserToAddRows = false;
			DataGridView_Свойства.AllowUserToDeleteRows = false;
			DataGridView_Свойства.AllowUserToResizeRows = false;
			DataGridView_Свойства.BackgroundColor = SystemColors.Window;
			DataGridView_Свойства.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			DataGridView_Свойства.Columns.AddRange(new DataGridViewColumn[] { Column_Метрика, Column_Значение });
			DataGridView_Свойства.GridColor = Color.LightGreen;
			DataGridView_Свойства.Location = new Point(12, 12);
			DataGridView_Свойства.Name = "DataGridView_Свойства";
			DataGridView_Свойства.ReadOnly = true;
			DataGridView_Свойства.RowHeadersVisible = false;
			DataGridView_Свойства.Size = new Size(525, 247);
			DataGridView_Свойства.TabIndex = 3;
			// 
			// Column_Метрика
			// 
			Column_Метрика.HeaderText = "Метрика";
			Column_Метрика.Name = "Column_Метрика";
			Column_Метрика.ReadOnly = true;
			Column_Метрика.Width = 300;
			// 
			// Column_Значение
			// 
			Column_Значение.HeaderText = "Значение";
			Column_Значение.Name = "Column_Значение";
			Column_Значение.ReadOnly = true;
			Column_Значение.Width = 200;
			// 
			// Form_Свойства
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(549, 317);
			Controls.Add(DataGridView_Свойства);
			Controls.Add(Button_OK);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Margin = new Padding(4);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_Свойства";
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Свойства";
			FormClosing += Form_Свойства_FormClosing;
			((System.ComponentModel.ISupportInitialize)DataGridView_Свойства).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Button Button_OK;
		private DataGridView DataGridView_Свойства;
		private DataGridViewTextBoxColumn Column_Метрика;
		private DataGridViewTextBoxColumn Column_Значение;
	}
}