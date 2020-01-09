using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Secrets
{
	public partial class JsonForm : Form
	{
		public JsonForm()
		{
			InitializeComponent();
		}

		private void JsonForm_Load(object sender, EventArgs e)
		{
			JsonTextBox.Text = Storage.Entries.Json;
			JsonTextBox.Select(0, 0);
		}

		private void JsonForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!JsonTextBox.Modified)
			{
				return;
			}

			var Answer = MessageBox.Show("Vnesti zminȋ?", "Pitannă", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

			if (Answer == DialogResult.Cancel)
			{
				e.Cancel = true;
				return;
			}

			if (Answer == DialogResult.Yes)
			{
				Storage.Entries.Json = JsonTextBox.Text;
			}

			JsonTextBox.Modified = false;
		}

		private void JsonTextBox_ModifiedChanged(object sender, EventArgs e)
		{
			if (JsonTextBox.Modified)
			{
				JsonTextBox.BackColor = Color.LightPink;
			}
			else
			{
				JsonTextBox.BackColor = Color.LightGreen;
			}
		}
	}
}
