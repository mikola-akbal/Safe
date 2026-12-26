namespace
Safe.Формы
{
	public
	partial
	class
	Form_Генерирование_Пароля
	{
		private
		static
		char[]
		большие_латинские =
		null;




		private
		static
		char[]
		Большие_Латинские
		{
			get
			{
				if (большие_латинские == null)
				{
					большие_латинские =
					new
					char[]
					{ 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
				}




				return
				большие_латинские;
			}
		}




		private
		static
		char[]
		маленькие_латинские =
		null;




		private
		static
		char[]
		Маленькие_Латинские
		{
			get
			{
				if (маленькие_латинские == null)
				{
					маленькие_латинские =
					new
					char[]
					{ 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
				}




				return
				маленькие_латинские;
			}
		}




		private
		static
		char[]
		числа =
		null;




		private
		static
		char[]
		Числа
		{
			get
			{
				if (числа == null)
				{
					числа =
					new
					char[]
					{ '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
				}




				return
				числа;
			}
		}




		private
		const
		char
		Подчёркивание =
		'_';




		private
		static
		char[]
		специальные =
		null;




		private
		static
		char[]
		Специальные
		{
			get
			{
				if (специальные == null)
				{
					специальные =
					new
					char[]
					{ '~', '`', '!', '@', '#', '№', '$', '%', '^', '&', '*', '(', ')', '-', '+', '=', '|', '/', '.', '{', '}', '[', ']', ':', ';', ',', '<', '>', '?' };
				}




				return
				специальные;
			}
		}




		/// <summary>
		/// Двойная кавычка - " - отдельно.
		/// Она может восприниматься как символ окончания строки.
		/// </summary>
		private
		const
		char
		Двойная_Кавычка =
		'"';




		/// <summary>
		/// Одинарная кавычка - ' - отдельно.
		/// Она может восприниматься как символ окончания строки.
		/// </summary>
		private
		const
		char
		Одинарная_Кавычка =
		'\'';




		/// <summary>
		/// Обратный слэш - \ - отдельно.
		/// В C, C++, C# - это экранирующий символ, т.е. при вставке в код будет экранирование следующего символа.
		/// WordPress не разрешает, чтобы он присутствовал в пароле.
		/// </summary>
		private
		const
		char
		Обратный_Слэш =
		'\\';




		private
		char[]
		Сформировать_Алфавит()
		{
			var
			Алфавит =
			new
			List<char>();




			if (CheckBox_Большие_Латинские.Checked)
			{
				Алфавит.AddRange(Большие_Латинские);
			}

			if (CheckBox_Маленькие_Латинские.Checked)
			{
				Алфавит.AddRange(Маленькие_Латинские);
			}

			if (CheckBox_Числа.Checked)
			{
				Алфавит.AddRange(Числа);
			}

			if (CheckBox_Подчёркивание.Checked)
			{
				Алфавит.Add(Подчёркивание);
			}

			if (CheckBox_Специальные.Checked)
			{
				Алфавит.AddRange(Специальные);
			}

			if (CheckBox_Двойная_Кавычка.Checked)
			{
				Алфавит.Add(Двойная_Кавычка);
			}

			if (CheckBox_Одинарная_Кавычка.Checked)
			{
				Алфавит.Add(Одинарная_Кавычка);
			}

			if (CheckBox_Обратный_Слэш.Checked)
			{
				Алфавит.Add(Обратный_Слэш);
			}




			return
			Алфавит.ToArray();
		}
	}
}
