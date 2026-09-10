using System.Globalization;
using Утилиты;




namespace
Safe.Формы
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

			Строка.Cells[0].Value = Перевод.Получить("Время сохранения:");

			Строка.Cells[1].Value = Workset.Данные.Неизменённые.Время_Сохранения.ToLocalTime().В_Строку();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.DarkGreen;

			Строка.Cells[0].Value = Перевод.Получить("Размер Файла:");

			Строка.Cells[1].Value = Файл.Представление_Размера(Файл.Размер());

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.Black;

			Строка.Cells[0].Value = Перевод.Получить("Версия Файла:");

			Строка.Cells[1].Value = Файл.Версия_Major().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.Goldenrod;

			Строка.Cells[0].Value = Перевод.Получить("Количество Папок:");

			Строка.Cells[1].Value = Workset.Данные.Неизменённые.Количество_Папок().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.CornflowerBlue;

			Строка.Cells[0].Value = Перевод.Получить("Количество Записей:");

			Строка.Cells[1].Value = Workset.Данные.Неизменённые.Количество_Записей().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.Green;

			Строка.Cells[0].Value = Перевод.Получить("Количество Строковых Секретов:");

			Строка.Cells[1].Value = Workset.Данные.Неизменённые.Количество_Строковых_Секретов().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.MediumSlateBlue;

			Строка.Cells[0].Value = Перевод.Получить("Количество Файловых Секретов:");

			Строка.Cells[1].Value = Workset.Данные.Неизменённые.Количество_Файловых_Секретов().ToString();

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.DarkMagenta;

			Строка.Cells[0].Value = Перевод.Получить("Размер строк:");

			Строка.Cells[0].ToolTipText = Перевод.Получить("Суммарный размер всех строк");

			Строка.Cells[1].Value = Файл.Представление_Размера(Workset.Данные.Неизменённые.Размер_Строк());

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;




			Строка =
			DataGridView_Свойства.Rows[DataGridView_Свойства.Rows.Add()];

			Строка.Height = Высота_Строки;

			Строка.DefaultCellStyle.ForeColor = Color.Olive;

			Строка.Cells[0].Value = Перевод.Получить("Размер файлов:");

			Строка.Cells[0].ToolTipText = Перевод.Получить("Суммарный размер всех файлов");

			Строка.Cells[1].Value = Файл.Представление_Размера(Workset.Данные.Неизменённые.Размер_Файлов());

			Строка.Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;




			DataGridView_Свойства.ResumeLayout();
		}
	}
}
