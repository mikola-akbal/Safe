using System;
using System.Windows.Forms;




namespace Секреты
{
	public partial class Главная_Форма : Form
	{
		public Главная_Форма(Данные Данные, string Пароль)
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;




			this.Изменяемые_Данные = Данные;

			this.Неизменённые_Данные = Данные.Полная_Копия();

			this.Пароль = Пароль;



			Группа_Полей.Enabled = false;
		}





		private void Главная_Форма_Load(object sender, EventArgs e)
		{
			Вывести_Данные();
		}




		private bool Есть_Ли_Изменения()
		{
			if (Пароль_Изменён)
			{
				return true;
			}

			if (!Изменяемые_Данные.Одинаковые(Неизменённые_Данные))
			{
				return true;
			}

			return false;
		}




		private void Пункт_Меню_Сохранить_Click(object sender, EventArgs e)
		{
			if (!Есть_Ли_Изменения())
			{
				return;
			}

			var Ответ = MessageBox.Show("Сохранить?", "Вопрос", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

			if (Ответ != DialogResult.OK)
			{
				return;
			}

			Сохранить();
		}




		private void Пункт_Меню_Выход_Click(object sender, EventArgs e)
		{
			Close();
		}




		private void Пункт_Меню_Изменить_Пароль_Click(object sender, EventArgs e)
		{
			var Form_Изменение_Пароля = new Form_Изменение_Пароля(Пароль);

			var Результат = Form_Изменение_Пароля.ShowDialog();

			if (Результат == DialogResult.OK)
			{
				Пароль = Form_Изменение_Пароля.Новый_Пароль;

				Пароль_Изменён = true;
			}
		}




		private void Пункт_Меню_О_Программе_Click(object sender, EventArgs e)
		{
			var Form_О_Программе = new Form_О_Программе();

			Form_О_Программе.ShowDialog();
		}




		private void Главная_Форма_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (!Есть_Ли_Изменения())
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
				Сохранить();
			}
		}




		private void Главная_Форма_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}




		private const char Символ_Пароля = '●';

		private void Кнопка_Показать_Пароль_Click(object sender, EventArgs e)
		{
			if (Поле_Пароля.PasswordChar == 0)
			{
				Поле_Пароля.PasswordChar = Символ_Пароля;
			}
			else
			{
				Поле_Пароля.PasswordChar = (char)0;
			}
		}




		private void Кнопка_Сгенерировать_Пароль_Click(object sender, EventArgs e)
		{
			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			var Form_Генерирование_Пароля = new Form_Генерирование_Пароля(выбранная_Запись.Генерирование_Пароля);

			var Результат = Form_Генерирование_Пароля.ShowDialog();

			if (Результат == DialogResult.OK)
			{
				Поле_Пароля.Text = Form_Генерирование_Пароля.Поле_Пароля.Text;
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




		private void Пункт_Меню_Добавить_Папку_Click(object sender, EventArgs e)
		{
			Добавить_Папку();
		}

		private void Пункт_Меню_Добавить_Папку_2_Click(object sender, EventArgs e)
		{
			Добавить_Папку();
		}




		private Запись Выбранная_Запись()
		{
			var Выбранный_Узел = Поле_Данных.SelectedNode;

			if (Выбранный_Узел == null)
			{
				return null;
			}

			if (Выбранный_Узел.Tag is Запись)
			{
				return (Выбранный_Узел.Tag as Запись);
			}

			return null;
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

		private void Поле_Длины_Пароля_EnabledChanged(object sender, EventArgs e)
		{
			if (Поле_Длины_Пароля.Enabled)
			{
				Поле_Длины_Пароля.Text = Поле_Пароля.Text.Length.ToString();
			}
			else
			{
				Поле_Длины_Пароля.Text = null;
			}
		}
	}
}
