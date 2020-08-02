using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Форма_Генерирования_Пароля : Form
	{
		public Форма_Генерирования_Пароля()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}

		// 95 символов - для обращения к элементу достаточно одного байта
		private static List<char> LatinUpper = new List<char> { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
		private static List<char> LatinLower = new List<char> { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
		private static List<char> Numbers    = new List<char> { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
		private const       char  Underline  = '_';
		private static List<char> Special    = new List<char> { '~', '`', '!', '@', '#', '№', '$', '%', '^', '&', '*', '(', ')', '-', '+', '=', '|', '/', '.', '{', '}', '[', ']', ':', ';', ',', '<', '>', '?' };

		/* Двойная кавычка - " - отдельно
		 * Она может воспринимацца как символ окончания строки
		*/
		private const       char  DoubleQuote = '"';

		/* Одинарная кавычка - ' - отдельно
		 * Она может воспринимацца как символ окончания строки
		*/
		private const       char  SingleQuote = '\'';

		/* Обратный слэш - \ - отдельно
		 * В C, C++, C# - это экранирующий символ, т.е. при вставке в код будет экранирование следующего символа
		 * WordPress не разрешает, чтобы он присуцтвовал в пароле
		*/
		private const       char  BackSlash = '\\';

		private char[] Получить_Алфавит()
		{
			var Source = new List<char>();

			if (LatinUpperCheckBox.Checked)
			{
				Source.AddRange(LatinUpper);
			}

			if (LatinLowerCheckBox.Checked)
			{
				Source.AddRange(LatinLower);
			}

			if (NumbersCheckBox.Checked)
			{
				Source.AddRange(Numbers);
			}

			if (UnderlineCheckBox.Checked)
			{
				Source.Add(Underline);
			}

			if (SpecialCheckBox.Checked)
			{
				Source.AddRange(Special);
			}

			if (DoubleQuoteCheckBox.Checked)
			{
				Source.Add(DoubleQuote);
			}

			if (SingleQuoteCheckBox.Checked)
			{
				Source.Add(SingleQuote);
			}

			if (BackSlashCheckBox.Checked)
			{
				Source.Add(BackSlash);
			}

			return Source.ToArray();
		}

		private void OKButton_Click(object sender, EventArgs e)
		{
			var Алфавит = Получить_Алфавит();

			if (Алфавит.Length <= 0)
			{
				MessageBox.Show("Должен быть выбран хотя бы один класс символов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (LengthTextBox.Text.Length == 0)
			{
				MessageBox.Show("Должна быть указана длина пароля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			int Длина = int.Parse(LengthTextBox.Text);

			string Пароль = Криптография.Генератор_Криптографически_Сильных_Паролей.Создать_Пароль(Алфавит, Длина);

			Поле_Пароля.Text = Пароль;

			DialogResult = DialogResult.OK;
		}

		private void LengthTextBox_KeyPress(object sender, KeyPressEventArgs e)
		{
			// Разрешаем ввод цифр
			if (e.KeyChar >= '0' && e.KeyChar <= '9')
			{
				return;
			}

			// BackSpace
			if (e.KeyChar == 8)
			{
				return;
			}

			// Другие символы в этом поле вводить нельзя
			e.Handled = true;
		}

		private void Форма_Генерирования_Пароля_Load(object sender, EventArgs e)
		{
			var ЗаписиListBox = Главная_Форма.Instance.ЗаписиListBox;
			var SelectedЗапись = ЗаписиListBox.SelectedItem as Запись;

			// Если у выбранного элемента параметры присуцтвуют - берём их
			if (SelectedЗапись.Параметры_Генерирования_Пароля != null)
			{
				LengthTextBox.Text = SelectedЗапись.Параметры_Генерирования_Пароля.Длина.ToString();
				LatinUpperCheckBox.Checked = SelectedЗапись.Параметры_Генерирования_Пароля.Большие_Латинские;
				LatinLowerCheckBox.Checked = SelectedЗапись.Параметры_Генерирования_Пароля.Маленькие_Латинские;
				NumbersCheckBox.Checked = SelectedЗапись.Параметры_Генерирования_Пароля.Числа;
				UnderlineCheckBox.Checked = SelectedЗапись.Параметры_Генерирования_Пароля.Подчёркивание;
				SpecialCheckBox.Checked = SelectedЗапись.Параметры_Генерирования_Пароля.Специальные;
				DoubleQuoteCheckBox.Checked = SelectedЗапись.Параметры_Генерирования_Пароля.Двойная_Кавычка;
				SingleQuoteCheckBox.Checked = SelectedЗапись.Параметры_Генерирования_Пароля.Одинарная_Кавычка;
				BackSlashCheckBox.Checked = SelectedЗапись.Параметры_Генерирования_Пароля.Обратный_Слэш;
			}
			// Если параметры отсуцтвуют - ставим по умолчанию
			else
			{
				/* 80 случайных знаков достаточно
				 * 95 ^ 80 = 1.7 * 10^158 - вариаций больше, чем в 512-ти битах
				*/
				LengthTextBox.Text = "80";

				// Как правило используемые по умолчанию включены
				LatinUpperCheckBox.Checked = true;
				LatinLowerCheckBox.Checked = true;
				NumbersCheckBox.Checked = true;
				UnderlineCheckBox.Checked = true;
				SpecialCheckBox.Checked = true;

				// Проблемные по умолчанию отключены
				DoubleQuoteCheckBox.Checked = false;
				SingleQuoteCheckBox.Checked = false;
				BackSlashCheckBox.Checked = false;

				return;
			}
		}

		private void Форма_Генерирования_Пароля_FormClosed(object sender, FormClosedEventArgs e)
		{
			if (DialogResult != DialogResult.OK)
			{
				return;
			}

			var ЗаписиListBox = Главная_Форма.Instance.ЗаписиListBox;
			var SelectedЗапись = ЗаписиListBox.SelectedItem as Запись;

			// Если объекта параметров ещё нет - создаём его
			if (SelectedЗапись.Параметры_Генерирования_Пароля == null)
			{
				SelectedЗапись.Параметры_Генерирования_Пароля = new Параметры_Генерирования_Пароля();
			}

			// Устанавливаем параметры
			SelectedЗапись.Параметры_Генерирования_Пароля.Длина = int.Parse(LengthTextBox.Text);
			SelectedЗапись.Параметры_Генерирования_Пароля.Большие_Латинские = LatinUpperCheckBox.Checked;
			SelectedЗапись.Параметры_Генерирования_Пароля.Маленькие_Латинские = LatinLowerCheckBox.Checked;
			SelectedЗапись.Параметры_Генерирования_Пароля.Числа = NumbersCheckBox.Checked;
			SelectedЗапись.Параметры_Генерирования_Пароля.Подчёркивание = UnderlineCheckBox.Checked;
			SelectedЗапись.Параметры_Генерирования_Пароля.Специальные = SpecialCheckBox.Checked;
			SelectedЗапись.Параметры_Генерирования_Пароля.Двойная_Кавычка = DoubleQuoteCheckBox.Checked;
			SelectedЗапись.Параметры_Генерирования_Пароля.Одинарная_Кавычка = SingleQuoteCheckBox.Checked;
			SelectedЗапись.Параметры_Генерирования_Пароля.Обратный_Слэш = BackSlashCheckBox.Checked;

			// Устанавливаем признак модификации
			Состояние.Modified = true;
			Состояние.UpdateListBox();
		}
	}
}
