using System.Globalization;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Список_Вхождений
	{
		private
		void
		Отобразить(List<Вхождение> Список_Вхождений)
		{
			DataGridView_Список_Вхождений.SuspendLayout();




			const
			int
			Высота_Строки = 22;




			foreach (var Вхождение in Список_Вхождений)
			{
				var
				Строка =
				DataGridView_Список_Вхождений.Rows[DataGridView_Список_Вхождений.Rows.Add()];

				Строка.Tag = Вхождение;

				Строка.Height = Высота_Строки;




				var
				Ячейка =
				Строка.Cells[0];

				Ячейка.Value = Строка_Целиком_Или_Начало_Строки(Вхождение.Строка);

				Ячейка.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

				if (Строка_Помещается_Целиком(Вхождение.Строка) == true)
				{
					Ячейка.ToolTipText = null;
				}
				else
				{
					Ячейка.ToolTipText = Вхождение.Строка;
				}




				Ячейка =
				Строка.Cells[1];

				Ячейка.Value = "-";

				Ячейка.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

				Ячейка.ToolTipText = null;




				Ячейка =
				Строка.Cells[2];

				Ячейка.Value = Вхождение.Количество.ToString();

				Ячейка.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

				Ячейка.ToolTipText = null;




				Ячейка =
				Строка.Cells[3];

				Ячейка.Value = "-";

				Ячейка.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

				Ячейка.ToolTipText = null;




				Ячейка =
				Строка.Cells[4];

				Ячейка.Value = Округлить_До_3_Значащих_Цифр(Вхождение.Частота * 100).ToString(CultureInfo.InvariantCulture) + " %";

				Ячейка.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

				Ячейка.ToolTipText = null;
			}




			DataGridView_Список_Вхождений.ResumeLayout();
		}




		private
		const
		int
		Максимальная_Длина_Строки =
		40;




		private
		static
		string
		Строка_Целиком_Или_Начало_Строки(string Строка)
		{
			if (Строка == null)
			{
				throw
				new
				ArgumentNullException("Строка == null");
			}




			if (Строка.Length <= Максимальная_Длина_Строки)
			{
				return
				Строка;
			}




			string
			Начало_Строки =
			Строка.Substring
			(
				startIndex:		0,
				length:			Максимальная_Длина_Строки - 3
			);




			Начало_Строки += "...";




			return
			Начало_Строки;
		}




		private
		static
		bool
		Строка_Помещается_Целиком(string Строка)
		{
			if (Строка == null)
			{
				throw
				new
				ArgumentNullException("Строка == null");
			}




			return
			Строка.Length <= Максимальная_Длина_Строки;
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
