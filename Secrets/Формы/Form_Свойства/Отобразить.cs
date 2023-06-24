using System;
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
			TextBox_Время_Сохранения.Text = Секреты.Данные.Неизменённые.Время_Сохранения.ToLocalTime().В_Строку();

			TextBox_Размер_Хранилища.Text = Представление_Размера(Хранилище.Размер());

			TextBox_Версия_Хранилища.Text = Хранилище.Версия_Major().ToString();

			TextBox_Количество_Папок.Text = Секреты.Данные.Неизменённые.Количество_Папок().ToString();

			TextBox_Количество_Записей.Text = Секреты.Данные.Неизменённые.Количество_Записей().ToString();

			TextBox_Количество_Строковых_Секретов.Text = Секреты.Данные.Неизменённые.Количество_Строковых_Секретов().ToString();

			TextBox_Количество_Файловых_Секретов.Text = Секреты.Данные.Неизменённые.Количество_Файловых_Секретов().ToString();

			TextBox_Количество_Символов.Text = Секреты.Данные.Неизменённые.Количество_Символов().ToString();
		}




		private
		static
		string
		Представление_Размера(Int32 Размер)
		{
			if (Размер < 1024)
			{
				return
				$"{Размер} B";
			}




			float
			Размер_Double =
			(float)Размер;




			float
			Размер_KiB =
			Размер_Double / 1024;




			if (Размер_KiB < 1024)
			{
				return
				$"{Округлить_До_4_Значащих_Цифр(Размер_KiB).ToString(CultureInfo.InvariantCulture)} KiB";
			}




			float
			Размер_MiB =
			Размер_KiB / 1024;




			if (Размер_MiB < 1024)
			{
				return
				$"{Округлить_До_4_Значащих_Цифр(Размер_MiB).ToString(CultureInfo.InvariantCulture)} MiB";
			}




			float
			Размер_GiB =
			Размер_MiB / 1024;




			if (Размер_GiB < 1024)
			{
				return
				$"{Округлить_До_4_Значащих_Цифр(Размер_GiB).ToString(CultureInfo.InvariantCulture)} GiB";
			}




			float
			Размер_TiB =
			Размер_GiB / 1024;




			if (Размер_TiB < 1024)
			{
				return
				$"{Округлить_До_4_Значащих_Цифр(Размер_TiB).ToString(CultureInfo.InvariantCulture)} TiB";
			}




			float
			Размер_PiB =
			Размер_TiB / 1024;




			if (Размер_PiB < 1024)
			{
				return
				$"{Округлить_До_4_Значащих_Цифр(Размер_PiB).ToString(CultureInfo.InvariantCulture)} PiB";
			}




			throw
			new
			Exception($"Размер слишком большой ({Размер})");
		}




		private
		static
		double
		Округлить_До_4_Значащих_Цифр(double Число)
		{
			int
			Количество_Дробных_Цифр;

			if (Число < 10)
			{
				Количество_Дробных_Цифр = 3;
			}
			else if (Число < 100)
			{
				Количество_Дробных_Цифр = 2;
			}
			else if (Число < 1000)
			{
				Количество_Дробных_Цифр = 1;
			}
			else
			{
				Количество_Дробных_Цифр = 0;
			}




			return
			Math.Round
			(
				value:		Число,
				digits:		Количество_Дробных_Цифр
			);
		}
	}
}
