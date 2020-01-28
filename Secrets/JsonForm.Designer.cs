namespace Secrets
{
	partial class JsonForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JsonForm));
			this.JsonTextBox = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// JsonTextBox
			// 
			this.JsonTextBox.BackColor = System.Drawing.Color.LightGreen;
			this.JsonTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
			this.JsonTextBox.Location = new System.Drawing.Point(2, 0);
			this.JsonTextBox.Margin = new System.Windows.Forms.Padding(8);
			this.JsonTextBox.MaxLength = 2147483647;
			this.JsonTextBox.Multiline = true;
			this.JsonTextBox.Name = "JsonTextBox";
			this.JsonTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
			this.JsonTextBox.Size = new System.Drawing.Size(612, 438);
			this.JsonTextBox.TabIndex = 1;
			this.JsonTextBox.WordWrap = false;
			this.JsonTextBox.ModifiedChanged += new System.EventHandler(this.JsonTextBox_ModifiedChanged);
			// 
			// JsonForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(616, 440);
			this.Controls.Add(this.JsonTextBox);
			this.Font = new System.Drawing.Font("Courier New", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.Name = "JsonForm";
			this.Padding = new System.Windows.Forms.Padding(2, 0, 2, 2);
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Секреты — редактирование";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.JsonForm_FormClosing);
			this.Load += new System.EventHandler(this.JsonForm_Load);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.TextBox JsonTextBox;
	}
}