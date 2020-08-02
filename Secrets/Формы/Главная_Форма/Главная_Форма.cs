using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма : Form
	{
		public Главная_Форма(Данные Данные, string Пароль)
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;




			Неизменённые_Данные = Данные;

			var Json_Строка = Данные.Получить_В_Виде_Json_Строки();

			this.Данные = new Данные();

			this.Данные.Установить_Из_Json_Строки(Json_Строка);

			this.Пароль = Пароль;



			Видимость_Полей(false);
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

			if (!Данные.Одинаковы(Неизменённые_Данные))
			{
				return true;
			}

			return false;
		}




		private void Сохранить()
		{
			Файл.Сохранить(Данные, Пароль);

			Вывести_Последнее_Сохранение();

			Пароль_Изменён = false;

			var Json_Строка = Данные.Получить_В_Виде_Json_Строки();

			Неизменённые_Данные.Установить_Из_Json_Строки(Json_Строка);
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
			var Форма_Изменения_Пароля = new Форма_Изменения_Пароля(Пароль);

			var Результат = Форма_Изменения_Пароля.ShowDialog();

			if (Результат == DialogResult.OK)
			{
				Пароль = Форма_Изменения_Пароля.Новый_Пароль;

				Пароль_Изменён = true;
			}
		}

		private void Пункт_Меню_О_Программе_Click(object sender, EventArgs e)
		{
			var Форма_О_Программе = new Форма_О_Программе();
			Форма_О_Программе.ShowDialog();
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




		private void Кнопка_Скопировать_Логин_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Логина.Text);
		}

		private void Кнопка_Скопировать_Пароль_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Пароля.Text);
		}

		private void Кнопка_Скопировать_Email_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Email.Text);
		}

		private void Кнопка_Скопировать_Серийный_Номер_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Серийного_Номера.Text);
		}

		private void Кнопка_Скопировать_Телефон_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Телефона.Text);
		}

		private void Кнопка_Скопировать_URL_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_URL.Text);
		}

		private void Кнопка_Скопировать_Информацию_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Информации.Text);
		}




		private void Кнопка_Сгенерировать_Пароль_Click(object sender, EventArgs e)
		{
			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			var Форма_Генерирования_Пароля = new Форма_Генерирования_Пароля(выбранная_Запись.Параметры_Генерирования_Пароля);

			var Результат = Форма_Генерирования_Пароля.ShowDialog();

			if (Результат == DialogResult.OK)
			{
				Поле_Пароля.Text = Форма_Генерирования_Пароля.Поле_Пароля.Text;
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




		private void Пункт_Меню_Добавить_Группу_Click(object sender, EventArgs e)
		{
			Добавить_Группу();
		}

		private void Пункт_Меню_Добавить_Группу_2_Click(object sender, EventArgs e)
		{
			Добавить_Группу();
		}

		private void Пункт_Меню_В_Виде_Json_Click(object sender, EventArgs e)
		{
			var Форма_Json = new Форма_Json(Данные);

			var Результат = Форма_Json.ShowDialog();

			if (Результат != DialogResult.OK)
			{
				return;
			}


		}




		private void Видимость_Полей(bool Состояние)
		{
			Метка_Имени.Visible = Состояние;
			Поле_Имени.Visible = Состояние;

			Метка_Логина.Visible = Состояние;
			Поле_Логина.Visible = Состояние;
			Кнопка_Скопировать_Логин.Visible = Состояние;

			Метка_Email.Visible = Состояние;
			Поле_Email.Visible = Состояние;
			Кнопка_Скопировать_Email.Visible = Состояние;

			Метка_Пароля.Visible = Состояние;
			Поле_Пароля.Visible = Состояние;
			Кнопка_Скопировать_Пароль.Visible = Состояние;
			Кнопка_Показать_Пароль.Visible = Состояние;
			Кнопка_Сгенерировать_Пароль.Visible = Состояние;

			Метка_Длины_Пароля.Visible = Состояние;
			Поле_Длины_Пароля.Visible = Состояние;
			Кнопка_Показать_Длину_Пароля.Visible = Состояние;

			Метка_Телефона.Visible = Состояние;
			Поле_Телефона.Visible = Состояние;
			Кнопка_Скопировать_Телефон.Visible = Состояние;

			Метка_Серийного_Номера.Visible = Состояние;
			Поле_Серийного_Номера.Visible = Состояние;
			Кнопка_Скопировать_Серийный_Номер.Visible = Состояние;

			Метка_URL.Visible = Состояние;
			Поле_URL.Visible = Состояние;
			Кнопка_Скопировать_URL.Visible = Состояние;
			Ссылка_URL.Visible = Состояние;

			Метка_Информации.Visible = Состояние;
			Поле_Информации.Visible = Состояние;
			Кнопка_Скопировать_Информацию.Visible = Состояние;
		}

		private void Вывести_Поля(Запись Запись)
		{
			Поле_Пароля.PasswordChar = Символ_Пароля;

			Поле_Имени.Text = Запись.Имя;
			Поле_Логина.Text = Запись.Логин;
			Поле_Email.Text = Запись.Email;
			Поле_Пароля.Text = Запись.Пароль;
			Поле_Телефона.Text = Запись.Телефон;
			Поле_Серийного_Номера.Text = Запись.Серийный_Номер;
			Поле_URL.Text = Запись.URL;
			Поле_Информации.Text = Запись.Информация;
		}




		private void Поле_Данных_AfterSelect(object sender, TreeViewEventArgs e)
		{
			var Выбранный_Узел = e.Node;

			if (Выбранный_Узел.Tag is Группа)
			{
				Видимость_Полей(false);
			}
			else if (Выбранный_Узел.Tag is Запись)
			{
				Видимость_Полей(true);

				var Запись = Выбранный_Узел.Tag as Запись;

				Вывести_Поля(Запись);
			}
			else
			{
				throw new Exception("Выбранный_Узел.Tag может быть только Группой или Записью");
			}
		}




		private Запись Выбранная_Запись()
		{
			var Выбранный_Узел = Поле_Данных.SelectedNode;

			if (Выбранный_Узел.Tag is Запись)
			{
				return (Выбранный_Узел.Tag as Запись);
			}

			return null;
		}

		private Запись Соотвецтвующая_Неизменённая_Запись(Запись Запись)
		{
			foreach (var Группа in Неизменённые_Данные.Группы)
			{
				foreach (var Текущая_Запись in Группа.Записи)
				{
					if (Текущая_Запись.Id == Запись.Id)
					{
						return Текущая_Запись;
					}
				}
			}

			return null;
		}




		private readonly Color Цвет_Изменений_Нет = Color.LightGreen;
		private readonly Color Цвет_Есть_Изменения = Color.LightPink;

		private void Поле_Имени_TextChanged(object sender, EventArgs e)
		{
			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Имя = Поле_Имени.Text;

			var Неизменённая_Запись = Соотвецтвующая_Неизменённая_Запись(выбранная_Запись);

			if (Неизменённая_Запись == null)
			{
				Поле_Имени.BackColor = Цвет_Есть_Изменения;

				return;
			}

			if (Неизменённая_Запись.Имя != выбранная_Запись.Имя)
			{
				Поле_Имени.BackColor = Цвет_Есть_Изменения;
			}
			else
			{
				Поле_Имени.BackColor = Цвет_Изменений_Нет;
			}
		}

		private void Поле_Логина_TextChanged(object sender, EventArgs e)
		{
			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Логин = Поле_Логина.Text;

			var Неизменённая_Запись = Соотвецтвующая_Неизменённая_Запись(выбранная_Запись);

			if (Неизменённая_Запись == null)
			{
				Поле_Логина.BackColor = Цвет_Есть_Изменения;

				return;
			}

			if (Неизменённая_Запись.Логин != выбранная_Запись.Логин)
			{
				Поле_Логина.BackColor = Цвет_Есть_Изменения;
			}
			else
			{
				Поле_Логина.BackColor = Цвет_Изменений_Нет;
			}
		}

		private void Поле_Email_TextChanged(object sender, EventArgs e)
		{
			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Email = Поле_Email.Text;

			var Неизменённая_Запись = Соотвецтвующая_Неизменённая_Запись(выбранная_Запись);

			if (Неизменённая_Запись == null)
			{
				Поле_Email.BackColor = Цвет_Есть_Изменения;

				return;
			}

			if (Неизменённая_Запись.Email != выбранная_Запись.Email)
			{
				Поле_Email.BackColor = Цвет_Есть_Изменения;
			}
			else
			{
				Поле_Email.BackColor = Цвет_Изменений_Нет;
			}
		}

		private void Поле_Пароля_TextChanged(object sender, EventArgs e)
		{
			if (Поле_Длины_Пароля.Enabled)
			{
				Поле_Длины_Пароля.Text = Поле_Пароля.Text.Length.ToString();
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Пароль = Поле_Пароля.Text;

			var Неизменённая_Запись = Соотвецтвующая_Неизменённая_Запись(выбранная_Запись);

			if (Неизменённая_Запись == null)
			{
				Поле_Пароля.BackColor = Цвет_Есть_Изменения;

				return;
			}

			if (Неизменённая_Запись.Пароль != выбранная_Запись.Пароль)
			{
				Поле_Пароля.BackColor = Цвет_Есть_Изменения;
			}
			else
			{
				Поле_Пароля.BackColor = Цвет_Изменений_Нет;
			}
		}

		private void Поле_Телефона_TextChanged(object sender, EventArgs e)
		{
			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Телефон = Поле_Телефона.Text;

			var Неизменённая_Запись = Соотвецтвующая_Неизменённая_Запись(выбранная_Запись);

			if (Неизменённая_Запись == null)
			{
				Поле_Телефона.BackColor = Цвет_Есть_Изменения;

				return;
			}

			if (Неизменённая_Запись.Телефон != выбранная_Запись.Телефон)
			{
				Поле_Телефона.BackColor = Цвет_Есть_Изменения;
			}
			else
			{
				Поле_Телефона.BackColor = Цвет_Изменений_Нет;
			}
		}

		private void Поле_Серийного_Номера_TextChanged(object sender, EventArgs e)
		{
			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Серийный_Номер = Поле_Серийного_Номера.Text;

			var Неизменённая_Запись = Соотвецтвующая_Неизменённая_Запись(выбранная_Запись);

			if (Неизменённая_Запись == null)
			{
				Поле_Серийного_Номера.BackColor = Цвет_Есть_Изменения;

				return;
			}

			if (Неизменённая_Запись.Серийный_Номер != выбранная_Запись.Серийный_Номер)
			{
				Поле_Серийного_Номера.BackColor = Цвет_Есть_Изменения;
			}
			else
			{
				Поле_Серийного_Номера.BackColor = Цвет_Изменений_Нет;
			}
		}

		private void Поле_URL_TextChanged(object sender, EventArgs e)
		{
			if (Поле_URL.Text.Length > 0)
			{
				Ссылка_URL.Enabled = true;
			}
			else
			{
				Ссылка_URL.Enabled = false;
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.URL = Поле_URL.Text;

			var Неизменённая_Запись = Соотвецтвующая_Неизменённая_Запись(выбранная_Запись);

			if (Неизменённая_Запись == null)
			{
				Поле_URL.BackColor = Цвет_Есть_Изменения;

				return;
			}

			if (Неизменённая_Запись.URL != выбранная_Запись.URL)
			{
				Поле_URL.BackColor = Цвет_Есть_Изменения;
			}
			else
			{
				Поле_URL.BackColor = Цвет_Изменений_Нет;
			}
		}

		private void Поле_Информации_TextChanged(object sender, EventArgs e)
		{
			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Информация = Поле_Информации.Text;

			var Неизменённая_Запись = Соотвецтвующая_Неизменённая_Запись(выбранная_Запись);

			if (Неизменённая_Запись == null)
			{
				Поле_Информации.BackColor = Цвет_Есть_Изменения;

				return;
			}

			if (Неизменённая_Запись.Информация != выбранная_Запись.Информация)
			{
				Поле_Информации.BackColor = Цвет_Есть_Изменения;
			}
			else
			{
				Поле_Информации.BackColor = Цвет_Изменений_Нет;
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
	}
}
