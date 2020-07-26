using System;
using System.Drawing;
using System.Windows.Forms;

namespace Secrets
{
	public partial class Форма_Json : Form
	{
		public Форма_Json()
		{
			InitializeComponent();
		}

		private void Форма_Json_Load(object sender, EventArgs e)
		{
			JsonTextBox.Text = Data.GetJson();
			JsonTextBox.Select(0, 0);
		}

		private void Форма_Json_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!JsonTextBox.Modified)
			{
				return;
			}

			var Answer = MessageBox.Show("Внести изменения?", "Вопрос", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

			if (Answer == DialogResult.Cancel)
			{
				e.Cancel = true;
				return;
			}

			if (Answer == DialogResult.Yes)
			{
				Data.SetJson(JsonTextBox.Text);
				Состояние.Modified = true;
				Состояние.UpdateListBox();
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
