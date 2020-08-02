using System;
using System.Drawing;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма : Form
	{
		public Главная_Форма()
		{
			InitializeComponent();
		}




		/// <summary>
		/// Находит Главную Форму, если она есть - вызов главным потоком.
		/// Возвращает null, если Главная Форма не найдена.
		/// </summary>
		public static Главная_Форма Найти_Главную_Форму()
		{
			foreach (var Объект in Application.OpenForms)
			{
				if (Объект is Главная_Форма)
				{
					var Форма = Объект as Главная_Форма;

					return Форма;
				}
			}

			// Главной Формы нет
			return null;
		}




		private void Главная_Форма_Load(object sender, EventArgs e)
		{
			Метка_Последнего_Сохранения.Text = Состояние.Изменяемые_Данные.Последнее_Сохранение.ToString("yyyy.MM.dd HH:mm:ss");

			foreach (var Группа in Состояние.Изменяемые_Данные.Группы)
			{
				var Узел_Группы = Поле_Данных.Nodes.Add(Группа.Имя);

				Узел_Группы.Tag = Группа;

				Узел_Группы.ForeColor = Color.Navy;




				var Контекстное_Меню = new ContextMenuStrip();

				var Пункт_Меню = Контекстное_Меню.Items.Add("Добавить контакт в группу");

				Пункт_Меню.Click += delegate (object sender, EventArgs e) { Добавить_Контакт_В_Группу_Контактов(Группа_Контактов); };

				Пункт_Меню = Контекстное_Меню.Items.Add("Изменить имя группы");

				Пункт_Меню.Click += delegate (object sender, EventArgs e) { Изменить_Имя_Группы_Контактов(Группа_Контактов); };

				Контекстное_Меню.Items.Add("-");

				Пункт_Меню = Контекстное_Меню.Items.Add("Удалить группу");

				Пункт_Меню.Click += delegate (object sender, EventArgs e) { Удалить_Группу_Контактов(Группа_Контактов); };

				Узел_Группы.ContextMenuStrip = Контекстное_Меню;




				foreach (var Запись in Группа.Записи)
				{
					var Узел_Записи = Поле_Данных.Nodes.Add(Запись.Имя);

					Узел_Записи.Tag = Запись;

					Узел_Записи.ForeColor = Color.Green;
				}
			}
		}

		private void Пункт_Меню_Json_Click(object sender, EventArgs e)
		{
			var Форма_Json = new Форма_Json();
			Форма_Json.ShowDialog();
		}

		private void Пункт_Меню_Сохранить_Click(object sender, EventArgs e)
		{
			if (!Состояние.Modified)
			{
				return;
			}

			var Ответ = MessageBox.Show("Сохранить?", "Вопрос", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

			if (Ответ != DialogResult.OK)
			{
				return;
			}

			Файл.Сохранить();
		}

		private void Пункт_Меню_Выход_Click(object sender, EventArgs e)
		{
			if (!Состояние.Modified)
			{
				Close();
				return;
			}

			var Ответ = MessageBox.Show("Сохранить перед закрытием?", "Вопрос", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

			if (Ответ == DialogResult.Cancel)
			{
				return;
			}

			if (Ответ == DialogResult.Yes)
			{
				Файл.Сохранить();
			}

			Close();
		}

		private void Пункт_Меню_Изменить_Пароль_Click(object sender, EventArgs e)
		{
			var Форма_Изменения_Пароля = new Форма_Изменения_Пароля();
			Форма_Изменения_Пароля.ShowDialog();
		}

		private void Пункт_Меню_О_Программе_Click(object sender, EventArgs e)
		{
			var Форма_О_Программе = new Форма_О_Программе();
			Форма_О_Программе.ShowDialog();
		}

		private void Главная_Форма_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!Состояние.Modified)
			{
				return;
			}

			var Ответ = MessageBox.Show("Сохранить перед закрытием?", "Вопрос", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

			if (Ответ == DialogResult.Cancel)
			{
				e.Cancel = true;
				return;
			}

			if (Ответ == DialogResult.Yes)
			{
				Файл.Сохранить();
			}
		}

		private void Главная_Форма_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}

		private void EnableEditControls(bool Enable)
		{
			Поле_Имени.Enabled = Enable;
			Поле_Логина.Enabled = Enable;
			Поле_Пароля.Enabled = Enable;
			Поле_Email.Enabled = Enable;
			Поле_Серийного_Номера.Enabled = Enable;
			Поле_Телефона.Enabled = Enable;
			Поле_URL.Enabled = Enable;
			Поле_Информации.Enabled = Enable;

			Кнопка_Скопировать_Логин.Enabled = Enable;
			Кнопка_Скопировать_Пароль.Enabled = Enable;
			Кнопка_Скопировать_Email.Enabled = Enable;
			Кнопка_Скопировать_Серийный_Номер.Enabled = Enable;
			Кнопка_Скопировать_Телефон.Enabled = Enable;
			Кнопка_Скопировать_URL.Enabled = Enable;
			Кнопка_Скопировать_Информацию.Enabled = Enable;

			Кнопка_Показать_Пароль.Enabled = Enable;
			Кнопка_Генерировать_Пароль.Enabled = Enable;
			Кнопка_Показать_Длину_Пароля.Enabled = Enable;
		}

		// Выбранный элемент, отображаемый в поля редактирования
		private Запись SelectedЗапись { get; set; }

		private void ЗаписиListBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			SelectedЗапись = null;

			var selectedЗапись = ЗаписиListBox.SelectedItem as Запись;

			if (selectedЗапись != null)
			{
				Поле_Имени.Text = selectedЗапись.Имя;
				Поле_Логина.Text = selectedЗапись.Логин;
				Поле_Пароля.Text = selectedЗапись.Пароль;
				Поле_Email.Text = selectedЗапись.Email;
				Поле_Серийного_Номера.Text = selectedЗапись.Серийный_Номер;
				Поле_Телефона.Text = selectedЗапись.Телефон;
				Поле_URL.Text = selectedЗапись.URL;
				Поле_Информации.Text = selectedЗапись.Информация;

				EnableEditControls(true);
			}
			else
			{
				Поле_Имени.Text = "";
				Поле_Логина.Text = "";
				Поле_Пароля.Text = "";
				Поле_Email.Text = "";
				Поле_Серийного_Номера.Text = "";
				Поле_Телефона.Text = "";
				Поле_URL.Text = "";
				Поле_Информации.Text = "";

				EnableEditControls(false);
			}

			Поле_Имени.Modified = false;
			Поле_Логина.Modified = false;
			Поле_Пароля.Modified = false;
			Поле_Email.Modified = false;
			Поле_Серийного_Номера.Modified = false;
			Поле_Телефона.Modified = false;
			Поле_URL.Modified = false;
			Поле_Информации.Modified = false;

			Поле_Пароля.PasswordChar = PasswordChar;

			Поле_Длины_Пароля.Enabled = false;
			Поле_Длины_Пароля.Text = null;

			SelectedЗапись = selectedЗапись;

			Состояние.UpdateListBox();
		}

		private const char PasswordChar = '●';

		private void Кнопка_Показать_Пароль_Click(object sender, EventArgs e)
		{
			if (Поле_Пароля.PasswordChar == 0)
			{
				Поле_Пароля.PasswordChar = PasswordChar;
			}
			else
			{
				Поле_Пароля.PasswordChar = (char)0;
			}
		}

		private void Кнопка_Скопировать_Логин_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)Поле_Логина.Text);
		}

		private void Кнопка_Скопировать_Пароль_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)Поле_Пароля.Text);
		}

		private void Кнопка_Скопировать_Email_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)Поле_Email.Text);
		}

		private void Кнопка_Скопировать_Серийный_Номер_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)Поле_Серийного_Номера.Text);
		}

		private void Кнопка_Скопировать_Телефон_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)Поле_Телефона.Text);
		}

		private void Кнопка_Скопировать_URL_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)Поле_URL.Text);
		}

		private void Кнопка_Скопировать_Информацию_Click(object sender, EventArgs e)
		{
			Clipboard.SetData(DataFormats.Text, (Object)Поле_Информации.Text);
		}

		private void AddЗаписьButton_Click(object sender, EventArgs e)
		{
			Состояние.Новая_Запись();
		}

		private void Кнопка_Удалить_Запись_Click(object sender, EventArgs e)
		{
			if (SelectedЗапись != null)
			{
				var Ответ = MessageBox.Show($"Удалить запись \"{SelectedЗапись.Имя}\"?", "Вопрос", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

				if (Ответ != DialogResult.OK)
				{
					return;
				}

				Состояние.Удалить_Запись(SelectedЗапись);
			}
		}

		private void Кнопка_Очистить_Фильтр_Click(object sender, EventArgs e)
		{
			Поле_Фильтра.Text = "";
		}

		private void Поле_Фильтра_TextChanged(object sender, EventArgs e)
		{
			Состояние.UpdateListBox();
		}

		private void Поле_Имени_TextChanged(object sender, EventArgs e)
		{
			if (SelectedЗапись != null)
			{
				if (SelectedЗапись.Имя != Поле_Имени.Text)
				{
					SelectedЗапись.Имя = Поле_Имени.Text;
					Состояние.Modified = true;
					Состояние.UpdateListBox();
				}
			}
		}

		private void Поле_Логина_TextChanged(object sender, EventArgs e)
		{
			if (SelectedЗапись != null)
			{
				if (SelectedЗапись.Логин != Поле_Логина.Text)
				{
					SelectedЗапись.Логин = Поле_Логина.Text;
					Состояние.Modified = true;
					Состояние.UpdateListBox();
				}
			}
		}

		private void Поле_Пароля_TextChanged(object sender, EventArgs e)
		{
			if (Поле_Длины_Пароля.Enabled)
			{
				Поле_Длины_Пароля.Text = Поле_Пароля.Text.Length.ToString();
			}

			if (SelectedЗапись != null)
			{
				if (SelectedЗапись.Пароль != Поле_Пароля.Text)
				{
					SelectedЗапись.Пароль = Поле_Пароля.Text;
					Состояние.Modified = true;
					Состояние.UpdateListBox();
				}
			}
		}

		private void Поле_Email_TextChanged(object sender, EventArgs e)
		{
			if (SelectedЗапись != null)
			{
				if (SelectedЗапись.Email != Поле_Email.Text)
				{
					SelectedЗапись.Email = Поле_Email.Text;
					Состояние.Modified = true;
					Состояние.UpdateListBox();
				}
			}
		}

		private void Поле_Серийного_Номера_TextChanged(object sender, EventArgs e)
		{
			if (SelectedЗапись != null)
			{
				if (SelectedЗапись.Серийный_Номер != Поле_Серийного_Номера.Text)
				{
					SelectedЗапись.Серийный_Номер = Поле_Серийного_Номера.Text;
					Состояние.Modified = true;
					Состояние.UpdateListBox();
				}
			}
		}

		private void Поле_Телефона_TextChanged(object sender, EventArgs e)
		{
			if (SelectedЗапись != null)
			{
				if (SelectedЗапись.Телефон != Поле_Телефона.Text)
				{
					SelectedЗапись.Телефон = Поле_Телефона.Text;
					Состояние.Modified = true;
					Состояние.UpdateListBox();
				}
			}
		}

		private void Поле_URL_TextChanged(object sender, EventArgs e)
		{
			if (SelectedЗапись != null)
			{
				if (SelectedЗапись.URL != Поле_URL.Text)
				{
					SelectedЗапись.URL = Поле_URL.Text;
					Состояние.Modified = true;
					Состояние.UpdateListBox();
				}
			}

			if (Поле_URL.Text.Length > 0)
			{
				Ссылка_URL.Enabled = true;
			}
			else
			{
				Ссылка_URL.Enabled = false;
			}
		}

		private void Поле_Информации_TextChanged(object sender, EventArgs e)
		{
			if (SelectedЗапись != null)
			{
				if (SelectedЗапись.Информация != Поле_Информации.Text)
				{
					SelectedЗапись.Информация = Поле_Информации.Text;
					Состояние.Modified = true;
					Состояние.UpdateListBox();
				}
			}
		}

		private void Поле_Имени_ModifiedChanged(object sender, EventArgs e)
		{
			if (Поле_Имени.Modified)
			{
				Поле_Имени.BackColor = Color.LightPink;
			}
			else
			{
				Поле_Имени.BackColor = Color.LightGreen;
			}
		}

		private void Поле_Логина_ModifiedChanged(object sender, EventArgs e)
		{
			if (Поле_Логина.Modified)
			{
				Поле_Логина.BackColor = Color.LightPink;
			}
			else
			{
				Поле_Логина.BackColor = Color.LightGreen;
			}
		}

		private void Поле_Пароля_ModifiedChanged(object sender, EventArgs e)
		{
			if (Поле_Пароля.Modified)
			{
				Поле_Пароля.BackColor = Color.LightPink;
			}
			else
			{
				Поле_Пароля.BackColor = Color.LightGreen;
			}
		}

		private void Поле_Email_ModifiedChanged(object sender, EventArgs e)
		{
			if (Поле_Email.Modified)
			{
				Поле_Email.BackColor = Color.LightPink;
			}
			else
			{
				Поле_Email.BackColor = Color.LightGreen;
			}
		}

		private void Поле_Серийного_Номера_ModifiedChanged(object sender, EventArgs e)
		{
			if (Поле_Серийного_Номера.Modified)
			{
				Поле_Серийного_Номера.BackColor = Color.LightPink;
			}
			else
			{
				Поле_Серийного_Номера.BackColor = Color.LightGreen;
			}
		}

		private void Поле_Телефона_ModifiedChanged(object sender, EventArgs e)
		{
			if (Поле_Телефона.Modified)
			{
				Поле_Телефона.BackColor = Color.LightPink;
			}
			else
			{
				Поле_Телефона.BackColor = Color.LightGreen;
			}
		}

		private void Поле_URL_ModifiedChanged(object sender, EventArgs e)
		{
			if (Поле_URL.Modified)
			{
				Поле_URL.BackColor = Color.LightPink;
			}
			else
			{
				Поле_URL.BackColor = Color.LightGreen;
			}
		}

		private void Поле_Информации_ModifiedChanged(object sender, EventArgs e)
		{
			if (Поле_Информации.Modified)
			{
				Поле_Информации.BackColor = Color.LightPink;
			}
			else
			{
				Поле_Информации.BackColor = Color.LightGreen;
			}
		}

		private void Пункт_Меню_Перезагрузить_Click(object sender, EventArgs e)
		{
			ЗаписиListBox.Items.Clear();
			Состояние.UpdateListBox();
			ЗаписиListBox_SelectedIndexChanged(null, null);
		}

		private void Кнопка_Генерировать_Пароль_Click(object sender, EventArgs e)
		{
			var Форма_Генерирования_Пароля = new Форма_Генерирования_Пароля();
			var DialogResult = Форма_Генерирования_Пароля.ShowDialog();

			if (DialogResult == DialogResult.OK)
			{
				Поле_Пароля.Text = Форма_Генерирования_Пароля.Поле_Пароля.Text;
				Поле_Пароля.Modified = true;
			}
		}

		private void Кнопка_Показать_Длину_Пароля_Click(object sender, EventArgs e)
		{
			if (Поле_Длины_Пароля.Enabled)
			{
				Поле_Длины_Пароля.Enabled = false;
				Поле_Длины_Пароля.Text = null;
			}
			else
			{
				Поле_Длины_Пароля.Enabled = true;
				Поле_Длины_Пароля.Text = Поле_Пароля.Text.Length.ToString();
			}
		}

		private void Ссылка_URL_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			// Если в поле URL что-то присуцтвует
			if (Поле_URL.Text.Length > 0)
			{
				string URL = Поле_URL.Text;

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
