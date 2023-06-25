using System;
using System.Globalization;




namespace Секреты
{
	/// <summary>
	/// Файл
	/// </summary>
	public
	static
	class
	Файл
	{
		/// <summary>
		/// Возвращает строковое представление размера файла
		/// с использованием двоичных префиксов кратности B, KiB, MiB, GiB, и т.д.
		/// </summary>
		public
		static
		string
		Представление_Размера(Int64 Размер)
		{
			if (Размер < 0)
			{
				throw
				new
				ArgumentOutOfRangeException($"Размер ({Размер}) < 0");
			}




			if (Размер < 1024)
			{
				return
				$"{Размер} B";
			}




			double
			Размер_Double =
			(double)Размер;




			double
			Размер_KiB =
			Размер_Double / 1024;




			if (Размер_KiB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_KiB).ToString(CultureInfo.InvariantCulture)} KiB";
			}




			double
			Размер_MiB =
			Размер_KiB / 1024;




			if (Размер_MiB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_MiB).ToString(CultureInfo.InvariantCulture)} MiB";
			}




			double
			Размер_GiB =
			Размер_MiB / 1024;




			if (Размер_GiB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_GiB).ToString(CultureInfo.InvariantCulture)} GiB";
			}




			double
			Размер_TiB =
			Размер_GiB / 1024;




			if (Размер_TiB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_TiB).ToString(CultureInfo.InvariantCulture)} TiB";
			}




			double
			Размер_PiB =
			Размер_TiB / 1024;




			if (Размер_PiB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_PiB).ToString(CultureInfo.InvariantCulture)} PiB";
			}




			throw
			new
			Exception($"Размер слишком большой ({Размер})");
		}




		private
		static
		double
		Округлить_До_3_Значащих_Цифр(double Число)
		{
			if (Число < 0)
			{
				throw
				new
				ArgumentOutOfRangeException($"Число ({Число}) < 0");
			}




			int
			Количество_Дробных_Цифр;

			if (Число < 10)
			{
				Количество_Дробных_Цифр = 2;
			}
			else if (Число < 100)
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
