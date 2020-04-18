using System;
using System.Drawing;
using System.Windows.Forms;

namespace Secrets
{
	public partial class MainForm : Form
	{
		public static MainForm Instance { get; set; }

		public MainForm()
		{
			InitializeComponent();
		}

		private void MainForm_Load(object sender, EventArgs e)
		{
			Instance = this;

			EntriesListBox.DisplayMember = "Name";
			EntriesListBox.ValueMember = "Id";

			Storage.Entries.UpdateListBox();
		}

		private void FileJsonToolStripMenuItem_Click(object sender, EventArgs e)
		{
			var JsonForm = new JsonForm();
			JsonForm.ShowDialog();
		}

		private void FileSaveToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (!Storage.Modified)
			{
				return;
			}

			var Answer = MessageBox.Show("Сохранить?", "Вопрос", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

			if (Answer != DialogResult.OK)
			{
				return;
			}

			Storage.File.Save();
		}

		private void FileCloseToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (!Storage.Modified)
			{
				Close();
				return;
			}

			var Answer = MessageBox.Show("Сохранить перед закрытием?", "Вопрос", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

			if (Answer == DialogResult.Cancel)
			{
				return;
			}

			if (Answer == DialogResult.Yes)
			{
				Storage.File.Save();
			}

			Close();
		}

		private void ChangePasswordToolStripMenuItem_Click(object sender, EventArgs e)
		{
			var ChangePasswordForm = new ChangePasswordForm();
			ChangePasswordForm.ShowDialog();
		}

		private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
		{
			var AboutForm = new AboutForm();
			AboutForm.ShowDialog();
		}

		private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!Storage.Modified)
			{
				return;
			}

			var Answer = MessageBox.Show("Сохранить перед закрытием?", "Вопрос", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

			if (Answer == DialogResult.Cancel)
			{
				e.Cancel = true;
				return;
			}

			if (Answer == DialogResult.Yes)
			{
				Storage.File.Save();
			}
		}

		private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}

		private void EnableEditControls(bool Enable)
		{
			NameTextBox.Enabled = Enable;
			LoginTextBox.Enabled = Enable;
			PasswordTextBox.Enabled = Enable;
			EmailTextBox.Enabled = Enable;
			SerialTextBox.Enabled = Enable;
			PhoneTextBox.Enabled = Enable;
			URLTextBox.Enabled = Enable;
			InfoTextBox.Enabled = Enable;

			CopyLoginButton.Enabled = Enable;
			CopyPasswordButton.Enabled = Enable;
			CopyEmailButton.Enabled = Enable;
			CopySerialButton.Enabled = Enable;
			CopyPhoneButton.Enabled = Enable;
			CopyURLButton.Enabled = Enable;
			CopyInfoButton.Enabled = Enable;

			ShowPasswordButton.Enabled = Enable;
			GeneratePasswordButton.Enabled = Enable;
			ShowPasswordLengthButton.Enabled = Enable;
		}

		// Выбранный элемент, отображаемый в поля редактирования
		private Entry SelectedEntry { get; set; }

		private void EntriesListBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			SelectedEntry = null;

			var selectedEntry = EntriesListBox.SelectedItem as Entry;

			if (selectedEntry != null)
			{
				NameTextBox.Text = selectedEntry.Name;
				LoginTextBox.Text = selectedEntry.Login;
				PasswordTextBox.Text = selectedEntry.Password;
				EmailTextBox.Text = selectedEntry.Email;
				SerialTextBox.Text = selectedEntry.Serial;
				PhoneTextBox.Text = selectedEntry.Phone;
				URLTextBox.Text = selectedEntry.URL;
				InfoTextBox.Text = selectedEntry.Info;

				EnableEditControls(true);
			}
			else
			{
				NameTextBox.Text = "";
				LoginTextBox.Text = "";
				PasswordTextBox.Text = "";
				EmailTextBox.Text = "";
				SerialTextBox.Text = "";
				PhoneTextBox.Text = "";
				URLTextBox.Text = "";
				InfoTextBox.Text = "";

				EnableEditControls(false);
			}

			NameTextBox.Modified = false;
			LoginTextBox.Modified = false;
			PasswordTextBox.Modified = false;
			EmailTextBox.Modified = false;
			SerialTextBox.Modified = false;
			PhoneTextBox.Modified = false;
			URLTextBox.Modified = false;
			InfoTextBox.Modified = false;

			if (PasswordTextBox.Text.Length > 0)
			{
				PasswordTextBox.PasswordChar = PasswordChar;

				PasswordLengthTextBox.Enabled = false;
				PasswordLengthTextBox.Text = null;
			}
			else
			{
				PasswordTextBox.PasswordChar = (char)0;

				PasswordLengthTextBox.Enabled = true;
				PasswordLengthTextBox.Text = "0";
			}

			SelectedEntry = selectedEntry;

			Storage.Entries.UpdateListBox();
		}

		private const char PasswordChar = '●';

		private void ShowPasswordButton_Click(object sender, EventArgs e)
		{
			if (PasswordTextBox.PasswordChar == 0)
			{
				PasswordTextBox.PasswordChar = PasswordChar;
			}
			else
			{
				PasswordTextBox.PasswordChar = (char)0;
			}
		}

		private void CopyLoginButton_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)LoginTextBox.Text);
		}

		private void CopyPasswordButton_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)PasswordTextBox.Text);
		}

		private void CopyEmailButton_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)EmailTextBox.Text);
		}

		private void CopySerialButton_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)SerialTextBox.Text);
		}

		private void CopyPhoneButton_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)PhoneTextBox.Text);
		}

		private void CopyURLButton_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)URLTextBox.Text);
		}

		private void CopyInfoButton_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)InfoTextBox.Text);
		}

		private void AddEntryButton_Click(object sender, EventArgs e)
		{
			Storage.Entries.New();
		}

		private void RemoveEntryButton_Click(object sender, EventArgs e)
		{
			if (SelectedEntry != null)
			{
				var Answer = MessageBox.Show($"Удалить запись \"{SelectedEntry.Name}\"?", "Вопрос", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

				if (Answer != DialogResult.OK)
				{
					return;
				}

				Storage.Entries.Remove(SelectedEntry);
			}
		}

		private void ClearFilterButton_Click(object sender, EventArgs e)
		{
			FilterTextBox.Text = "";
		}

		private void FilterTextBox_TextChanged(object sender, EventArgs e)
		{
			Storage.Entries.UpdateListBox();
		}

		private void NameTextBox_TextChanged(object sender, EventArgs e)
		{
			if (SelectedEntry != null)
			{
				if (SelectedEntry.Name != NameTextBox.Text)
				{
					SelectedEntry.Name = NameTextBox.Text;
					Storage.Modified = true;
					Storage.Entries.UpdateListBox();
				}
			}
		}

		private void LoginTextBox_TextChanged(object sender, EventArgs e)
		{
			if (SelectedEntry != null)
			{
				if (SelectedEntry.Login != LoginTextBox.Text)
				{
					SelectedEntry.Login = LoginTextBox.Text;
					Storage.Modified = true;
					Storage.Entries.UpdateListBox();
				}
			}
		}

		private void PasswordTextBox_TextChanged(object sender, EventArgs e)
		{
			if (PasswordLengthTextBox.Enabled)
			{
				PasswordLengthTextBox.Text = PasswordTextBox.Text.Length.ToString();
			}

			if (SelectedEntry != null)
			{
				if (SelectedEntry.Password != PasswordTextBox.Text)
				{
					SelectedEntry.Password = PasswordTextBox.Text;
					Storage.Modified = true;
					Storage.Entries.UpdateListBox();
				}
			}
		}

		private void EmailTextBox_TextChanged(object sender, EventArgs e)
		{
			if (SelectedEntry != null)
			{
				if (SelectedEntry.Email != EmailTextBox.Text)
				{
					SelectedEntry.Email = EmailTextBox.Text;
					Storage.Modified = true;
					Storage.Entries.UpdateListBox();
				}
			}
		}

		private void SerialTextBox_TextChanged(object sender, EventArgs e)
		{
			if (SelectedEntry != null)
			{
				if (SelectedEntry.Serial != SerialTextBox.Text)
				{
					SelectedEntry.Serial = SerialTextBox.Text;
					Storage.Modified = true;
					Storage.Entries.UpdateListBox();
				}
			}
		}

		private void PhoneTextBox_TextChanged(object sender, EventArgs e)
		{
			if (SelectedEntry != null)
			{
				if (SelectedEntry.Phone != PhoneTextBox.Text)
				{
					SelectedEntry.Phone = PhoneTextBox.Text;
					Storage.Modified = true;
					Storage.Entries.UpdateListBox();
				}
			}
		}

		private void URLTextBox_TextChanged(object sender, EventArgs e)
		{
			if (SelectedEntry != null)
			{
				if (SelectedEntry.URL != URLTextBox.Text)
				{
					SelectedEntry.URL = URLTextBox.Text;
					Storage.Modified = true;
					Storage.Entries.UpdateListBox();
				}
			}

			if (URLTextBox.Text.Length > 0)
			{
				URLLinkLabel.Enabled = true;
			}
			else
			{
				URLLinkLabel.Enabled = false;
			}
		}

		private void InfoTextBox_TextChanged(object sender, EventArgs e)
		{
			if (SelectedEntry != null)
			{
				if (SelectedEntry.Info != InfoTextBox.Text)
				{
					SelectedEntry.Info = InfoTextBox.Text;
					Storage.Modified = true;
					Storage.Entries.UpdateListBox();
				}
			}
		}

		private void NameTextBox_ModifiedChanged(object sender, EventArgs e)
		{
			if (NameTextBox.Modified)
			{
				NameTextBox.BackColor = Color.LightPink;
			}
			else
			{
				NameTextBox.BackColor = Color.LightGreen;
			}
		}

		private void LoginTextBox_ModifiedChanged(object sender, EventArgs e)
		{
			if (LoginTextBox.Modified)
			{
				LoginTextBox.BackColor = Color.LightPink;
			}
			else
			{
				LoginTextBox.BackColor = Color.LightGreen;
			}
		}

		private void PasswordTextBox_ModifiedChanged(object sender, EventArgs e)
		{
			if (PasswordTextBox.Modified)
			{
				PasswordTextBox.BackColor = Color.LightPink;
			}
			else
			{
				PasswordTextBox.BackColor = Color.LightGreen;
			}
		}

		private void EmailTextBox_ModifiedChanged(object sender, EventArgs e)
		{
			if (EmailTextBox.Modified)
			{
				EmailTextBox.BackColor = Color.LightPink;
			}
			else
			{
				EmailTextBox.BackColor = Color.LightGreen;
			}
		}

		private void SerialTextBox_ModifiedChanged(object sender, EventArgs e)
		{
			if (SerialTextBox.Modified)
			{
				SerialTextBox.BackColor = Color.LightPink;
			}
			else
			{
				SerialTextBox.BackColor = Color.LightGreen;
			}
		}

		private void PhoneTextBox_ModifiedChanged(object sender, EventArgs e)
		{
			if (PhoneTextBox.Modified)
			{
				PhoneTextBox.BackColor = Color.LightPink;
			}
			else
			{
				PhoneTextBox.BackColor = Color.LightGreen;
			}
		}

		private void URLTextBox_ModifiedChanged(object sender, EventArgs e)
		{
			if (URLTextBox.Modified)
			{
				URLTextBox.BackColor = Color.LightPink;
			}
			else
			{
				URLTextBox.BackColor = Color.LightGreen;
			}
		}

		private void InfoTextBox_ModifiedChanged(object sender, EventArgs e)
		{
			if (InfoTextBox.Modified)
			{
				InfoTextBox.BackColor = Color.LightPink;
			}
			else
			{
				InfoTextBox.BackColor = Color.LightGreen;
			}
		}

		private void ReloadToolStripMenuItem_Click(object sender, EventArgs e)
		{
			EntriesListBox.Items.Clear();
			Storage.Entries.UpdateListBox();
			EntriesListBox_SelectedIndexChanged(null, null);
		}

		private void GeneratePasswordButton_Click(object sender, EventArgs e)
		{
			var GeneratePasswordForm = new GeneratePasswordForm();
			var DialogResult = GeneratePasswordForm.ShowDialog();

			if (DialogResult == DialogResult.OK)
			{
				PasswordTextBox.Text = GeneratePasswordForm.PasswordTextBox.Text;
				PasswordTextBox.Modified = true;
			}
		}

		private void ShowPasswordLengthButton_Click(object sender, EventArgs e)
		{
			if (PasswordLengthTextBox.Enabled)
			{
				PasswordLengthTextBox.Enabled = false;
				PasswordLengthTextBox.Text = null;
			}
			else
			{
				PasswordLengthTextBox.Enabled = true;
				PasswordLengthTextBox.Text = PasswordTextBox.Text.Length.ToString();
			}
		}

		private void URLLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			// Если в поле URL что-то присуцтвует
			if (URLTextBox.Text.Length > 0)
			{
				string URL = URLTextBox.Text;

				bool URLCorrect = false;

				if (URL.IndexOf("www.") == 0)
				{
					URLCorrect = true;
				}
				else if (URL.IndexOf("https://") == 0)
				{
					URLCorrect = true;
				}
				else if (URL.IndexOf("http://") == 0)
				{
					URLCorrect = true;
				}
				else if (URL.IndexOf("file://") == 0)
				{
					URLCorrect = true;
				}

				if (!URLCorrect)
				{
					URL = "https://" + URL;
				}

				// Открываем ссылку
				System.Diagnostics.Process.Start(URL);
			}
		}
	}
}
