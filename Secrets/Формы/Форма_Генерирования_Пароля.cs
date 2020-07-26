using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Secrets
{
	public partial class Форма_Генерирования_Пароля : Form
	{
		public Форма_Генерирования_Пароля()
		{
			InitializeComponent();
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

			PasswordTextBox.Text = Пароль;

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
			var EntriesListBox = Главная_Форма.Instance.EntriesListBox;
			var SelectedEntry = EntriesListBox.SelectedItem as Entry;

			// Если у выбранного элемента параметры присуцтвуют - берём их
			if (SelectedEntry.GeneratePasswordParameters != null)
			{
				LengthTextBox.Text = SelectedEntry.GeneratePasswordParameters.Length.ToString();
				LatinUpperCheckBox.Checked = SelectedEntry.GeneratePasswordParameters.LatinUpper;
				LatinLowerCheckBox.Checked = SelectedEntry.GeneratePasswordParameters.LatinLower;
				NumbersCheckBox.Checked = SelectedEntry.GeneratePasswordParameters.Numbers;
				UnderlineCheckBox.Checked = SelectedEntry.GeneratePasswordParameters.Underline;
				SpecialCheckBox.Checked = SelectedEntry.GeneratePasswordParameters.Special;
				DoubleQuoteCheckBox.Checked = SelectedEntry.GeneratePasswordParameters.DoubleQuote;
				SingleQuoteCheckBox.Checked = SelectedEntry.GeneratePasswordParameters.SingleQuote;
				BackSlashCheckBox.Checked = SelectedEntry.GeneratePasswordParameters.BackSlash;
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

			var EntriesListBox = Главная_Форма.Instance.EntriesListBox;
			var SelectedEntry = EntriesListBox.SelectedItem as Entry;

			// Если объекта параметров ещё нет - создаём его
			if (SelectedEntry.GeneratePasswordParameters == null)
			{
				SelectedEntry.GeneratePasswordParameters = new GeneratePasswordParameters();
			}

			// Устанавливаем параметры
			SelectedEntry.GeneratePasswordParameters.Length     = int.Parse(LengthTextBox.Text);
			SelectedEntry.GeneratePasswordParameters.LatinUpper = LatinUpperCheckBox.Checked;
			SelectedEntry.GeneratePasswordParameters.LatinLower = LatinLowerCheckBox.Checked;
			SelectedEntry.GeneratePasswordParameters.Numbers    = NumbersCheckBox.Checked;
			SelectedEntry.GeneratePasswordParameters.Underline  = UnderlineCheckBox.Checked;
			SelectedEntry.GeneratePasswordParameters.Special = SpecialCheckBox.Checked;
			SelectedEntry.GeneratePasswordParameters.DoubleQuote = DoubleQuoteCheckBox.Checked;
			SelectedEntry.GeneratePasswordParameters.SingleQuote = SingleQuoteCheckBox.Checked;
			SelectedEntry.GeneratePasswordParameters.BackSlash = BackSlashCheckBox.Checked;

			// Устанавливаем признак модификации
			Состояние.Modified = true;
			Состояние.UpdateListBox();
		}
	}
}
