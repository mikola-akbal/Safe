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

		/* 95 символов - для обращения к элементу достаточно одного байта
		*/
		private static List<char> LatinUpper = new List<char> { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
		private static List<char> LatinLower = new List<char> { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
		private static List<char> Numbers    = new List<char> { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
		private static      char  Underline  = '_';
		private static List<char> Special    = new List<char> { '~', '`', '!', '@', '#', '№', '$', '%', '^', '&', '*', '(', ')', '-', '+', '=', '|', '\\', '/', '.', '{', '}', '[', ']', ':', ';', '"', '\'', ',', '<', '>', '?' };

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

				EmmiSoft.Cryptography.RandomNumberGenerator.GetBytes(RandomByteArray);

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
			/* Разрешаем ввод цифр
			*/
			if (e.KeyChar >= '0' && e.KeyChar <= '9')
			{
				return;
			}

			/* BackSpace
			*/
			if (e.KeyChar == 8)
			{
				return;
			}

			/* Другие символы в этом поле вводить нельзя
			*/
			e.Handled = true;
		}
	}
}
