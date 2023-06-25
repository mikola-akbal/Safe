using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Утилиты;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Свойства
	{
		private
		void
		Отобразить()
		{
			DataGridView_Свойства.SuspendLayout();




			DataGridView_Свойства.Rows.Clear();




			const
			int
			Высота_Строки = 32;




			var
			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.Navy;

			Строка.Cells[0].Value = "Время сохранения:";

			Строка.Cells[1].Value = Секреты.Данные.Неизменённые.Время_Сохранения.ToLocalTime().В_Строку();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.DarkGreen;

			Строка.Cells[0].Value = "Размер хранилища:";

			Строка.Cells[1].Value = Файл.Представление_Размера(Хранилище.Размер());

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.Black;

			Строка.Cells[0].Value = "Версия хранилища:";

			Строка.Cells[1].Value = Хранилище.Версия_Major().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.Goldenrod;

			Строка.Cells[0].Value = "Количество папок:";

			Строка.Cells[1].Value = Секреты.Данные.Неизменённые.Количество_Папок().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.CornflowerBlue;

			Строка.Cells[0].Value = "Количество записей:";

			Строка.Cells[1].Value = Секреты.Данные.Неизменённые.Количество_Записей().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.Green;

			Строка.Cells[0].Value = "Количество строковых секретов:";

			Строка.Cells[1].Value = Секреты.Данные.Неизменённые.Количество_Строковых_Секретов().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.MediumSlateBlue;

			Строка.Cells[0].Value = "Количество файловых секретов:";

			Строка.Cells[1].Value = Секреты.Данные.Неизменённые.Количество_Файловых_Секретов().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.DarkMagenta;

			Строка.Cells[0].Value = "Количество символов:";

			Строка.Cells[0].ToolTipText = "Количество символов UTF-16 во всех строках";

			Строка.Cells[1].Value = Секреты.Данные.Неизменённые.Количество_Символов().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.Olive;

			Строка.Cells[0].Value = "Количество байт:";

			Строка.Cells[0].ToolTipText = "Количество байт в телах всех файлов";

			Строка.Cells[1].Value = Секреты.Данные.Неизменённые.Количество_Байт().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			DataGridView_Свойства.ResumeLayout();
		}
	}
}
