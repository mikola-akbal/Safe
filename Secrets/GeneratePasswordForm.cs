using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Secrets
{
	public partial class GeneratePasswordForm : Form
	{
		public GeneratePasswordForm()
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

		private List<char> GetSource()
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

			return Source;
		}

		/* Дать случайные криптографически стойкие индексы
		 * 
		 * ResultListCount - количество элементов в результирующем списке
		 * 
		 * TargetListCount - количество элементов в целевом списке, на который этот список индексов нацелен,
		 * т.е. индексы должны иметь значения 0 ... (TargetListCount - 1)
		*/
		private List<int> GetRandomIndexes(int ResultListCount, int TargetListCount)
		{
			var RandomIndexes = new List<int>(ResultListCount);

			/* Генерируем случайные криптографические стойкие байты
			 * и превращаем их в индексы
			 * 
			 * Значение байта: 0...255 - этого достаточно для адресации всего источника,
			 * имеющего на данный момент всего 95 символов
			 * 
			 * Если взять просто остаток от деления, то получицца неравномерность распределения вероятностей
			 * Символы из начала списка будут встречацца чаще. Нам нужна равномерность распределения.
			 * 
			 * Если отбрасывать всё, что больше или равно TargetListCount, и брать только то, что меньше или равно,
			 * то может получицца слишком долгая сходимость функции
			 * Например, TargetListCount = 5 - 0..4 принимаем, 5...255 отбрасываем
			 * 
			 * Для равномерности и быстрой сходимости берём максимальный диапазон,
			 * в который TargetListCount помещаецца целое число раз,
			 * и от значения из этого диапазона уже берём остаток от деления
			*/

			int WholeCount = 256 / TargetListCount;
			int ByteValueBoundary = WholeCount * TargetListCount;

			while (RandomIndexes.Count < ResultListCount)
			{
				var RandomByteArray = new byte[ResultListCount - RandomIndexes.Count];

				EmmiSoft.Cryptography.CryptographicallyStrongRandomNumberGenerator.GetBytes(RandomByteArray);

				for (int Index = 0; Index < RandomByteArray.Length; Index++)
				{
					if (RandomByteArray[Index] < ByteValueBoundary)
					{
						RandomIndexes.Add(RandomByteArray[Index] % TargetListCount);
					}
				}
			}

			return RandomIndexes;
		}

		private void OKButton_Click(object sender, EventArgs e)
		{
			var Source = GetSource();

			if (Source.Count == 0)
			{
				MessageBox.Show("Должен быть выбран хотя бы один класс символов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (LengthTextBox.Text.Length == 0)
			{
				MessageBox.Show("Должна быть указана длина пароля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			int Length = int.Parse(LengthTextBox.Text);

			var RandomIndexes = GetRandomIndexes(Length, Source.Count);

			var StringBuilder = new StringBuilder(Length);

			foreach (var Index in RandomIndexes)
			{
				StringBuilder.Append(Source[Index]);
			}

			PasswordTextBox.Text = StringBuilder.ToString();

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

		private void GeneratePasswordForm_Load(object sender, EventArgs e)
		{
			var EntriesListBox = MainForm.Instance.EntriesListBox;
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

		private void GeneratePasswordForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			if (DialogResult != DialogResult.OK)
			{
				return;
			}

			var EntriesListBox = MainForm.Instance.EntriesListBox;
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
			State.Modified = true;
			State.UpdateListBox();
		}
	}
}
