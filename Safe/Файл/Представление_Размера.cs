using System.Globalization;




namespace
Safe
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Возвращает строковое представление размера файла
		/// с использованием двоичных префиксов кратности B, KB, MB, GB, и т.д.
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
			Размер_KB =
			Размер_Double / 1024;




			if (Размер_KB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_KB).ToString(CultureInfo.InvariantCulture)} KB";
			}




			double
			Размер_MB =
			Размер_KB / 1024;




			if (Размер_MB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_MB).ToString(CultureInfo.InvariantCulture)} MB";
			}




			double
			Размер_GB =
			Размер_MB / 1024;




			if (Размер_GB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_GB).ToString(CultureInfo.InvariantCulture)} GB";
			}




			double
			Размер_TB =
			Размер_GB / 1024;




			if (Размер_TB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_TB).ToString(CultureInfo.InvariantCulture)} TB";
			}




			double
			Размер_PB =
			Размер_TB / 1024;




			if (Размер_PB < 1024)
			{
				return
				$"{Округлить_До_3_Значащих_Цифр(Размер_PB).ToString(CultureInfo.InvariantCulture)} PB";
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
