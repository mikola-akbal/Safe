namespace Safe.Формы
{
	partial class Form_Список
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
			DataGridView_Список = new DataGridView();
			Column1 = new DataGridViewTextBoxColumn();
			Column2 = new DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)DataGridView_Список).BeginInit();
			SuspendLayout();
			// 
			// DataGridView_Список
			// 
			DataGridView_Список.BackgroundColor = SystemColors.Window;
			DataGridView_Список.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			DataGridView_Список.ColumnHeadersVisible = false;
			DataGridView_Список.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
			DataGridView_Список.Dock = DockStyle.Fill;
			DataGridView_Список.Location = new Point(0, 0);
			DataGridView_Список.Name = "DataGridView_Список";
			DataGridView_Список.RowHeadersVisible = false;
			DataGridView_Список.RowTemplate.Height = 25;
			DataGridView_Список.ShowCellErrors = false;
			DataGridView_Список.ShowEditingIcon = false;
			DataGridView_Список.ShowRowErrors = false;
			DataGridView_Список.Size = new Size(197, 212);
			DataGridView_Список.TabIndex = 1;
			// 
			// Column1
			// 
			Column1.HeaderText = "Column1";
			Column1.Name = "Column1";
			// 
			// Column2
			// 
			Column2.HeaderText = "Column2";
			Column2.Name = "Column2";
			// 
			// Form_Список
			// 
			AutoScaleDimensions = new SizeF(9F, 17F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(197, 212);
			ControlBox = false;
			Controls.Add(DataGridView_Список);
			Font = new Font("Courier New", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
			FormBorderStyle = FormBorderStyle.None;
			Margin = new Padding(4, 3, 4, 3);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form_Список";
			ShowIcon = false;
			ShowInTaskbar = false;
			((System.ComponentModel.ISupportInitialize)DataGridView_Список).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private DataGridView DataGridView_Список;
		private DataGridViewTextBoxColumn Column1;
		private DataGridViewTextBoxColumn Column2;
	}
}