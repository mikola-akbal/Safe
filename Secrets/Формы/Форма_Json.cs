using System;
using System.Drawing;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Форма_Json : Form
	{
		public Форма_Json()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}

		private void Форма_Json_Load(object sender, EventArgs e)
		{
			JsonTextBox.Text = Data.Получить_Json();
			JsonTextBox.Select(0, 0);
		}

		private void Форма_Json_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!JsonTextBox.Modified)
			{
				return;
			}

			var Ответ = MessageBox.Show("Внести изменения?", "Вопрос", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

			if (Ответ == DialogResult.Cancel)
			{
				e.Cancel = true;
				return;
			}

			if (Ответ == DialogResult.Yes)
			{
				Data.Установить_Json(JsonTextBox.Text);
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
