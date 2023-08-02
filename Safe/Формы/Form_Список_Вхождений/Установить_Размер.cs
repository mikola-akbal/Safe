namespace Safe.Формы
{
	public
	partial
	class
	Form_Список_Вхождений
	{
		private
		void
		Установить_Размер()
		{
			Установить_Ширины_Колонок();

			Установить_Размер_Формы();
		}




		private
		void
		Установить_Размер_Формы()
		{
			int
			Ширина =
			Суммарная_Ширина_Колонок() + 2;




			const
			int
			Максимальная_Высота =
			200;




			int
			Суммарная_Высота_Строк =
			this.Суммарная_Высота_Строк();




			int
			Высота;




			if (Суммарная_Высота_Строк > Максимальная_Высота)
			{
				Высота =
				Максимальная_Высота;
			}
			else
			{
				Высота =
				Суммарная_Высота_Строк;




				Высота +=
				2;
			}




			ClientSize =
			new Size
			(
				width:		Ширина,
				height:		Высота
			);
		}




		private
		int
		Суммарная_Ширина_Колонок()
		{
			int
			Суммарная_Ширина_Колонок =
			0;




			foreach (var Объект in DataGridView_Список_Вхождений.Columns)
			{
				if (Объект == null)
				{
					throw
					new
					Exception("Объект == null");
				}

				if ((Объект is DataGridViewColumn) == false)
				{
					throw
					new
					Exception($"(Объект is DataGridViewColumn) == false. Тип Объекта = {Объект.GetType().FullName}.");
				}




				var
				Колонка =
				Объект as DataGridViewColumn;




				Суммарная_Ширина_Колонок +=
				Колонка.Width;
			}




			return
			Суммарная_Ширина_Колонок;
		}




		private
		int
		Суммарная_Высота_Строк()
		{
			int
			Суммарная_Высота_Строк =
			0;




			foreach (var Объект in DataGridView_Список_Вхождений.Rows)
			{
				if (Объект == null)
				{
					throw
					new
					Exception("Объект == null");
				}

				if ((Объект is DataGridViewRow) == false)
				{
					throw
					new
					Exception($"(Объект is DataGridViewRow) == false. Тип Объекта = {Объект.GetType().FullName}.");
				}




				var
				Строка =
				Объект as DataGridViewRow;




				Суммарная_Высота_Строк +=
				Строка.Height;
			}




			return
			Суммарная_Высота_Строк;
		}




		private
		void
		Установить_Ширины_Колонок()
		{
			Установить_Ширину_Колонки_Строка();

			Установить_Ширину_Колонки_Дефис_0();

			Установить_Ширину_Колонки_Количество();

			Установить_Ширину_Колонки_Дефис_1();

			Установить_Ширину_Колонки_Частота();
		}




		private
		void
		Установить_Ширину_Колонки_Строка()
		{
			const
			int
			Индекс_Колонки =
			0;




			int
			Наибольшая_Ширина_Текста_В_Колонке =
			this.Наибольшая_Ширина_Текста_В_Колонке(Индекс_Колонки);




			int
			Ширина_Колонки =
			Наибольшая_Ширина_Текста_В_Колонке + 8;




			DataGridView_Список_Вхождений.Columns[Индекс_Колонки].Width =
			Ширина_Колонки;
		}




		private
		void
		Установить_Ширину_Колонки_Дефис_0()
		{
			const
			int
			Индекс_Колонки =
			1;




			var
			Размер_Текста =
			TextRenderer.MeasureText
			(
				text:	"-",
				font:	DataGridView_Список_Вхождений.Font
			);




			int
			Ширина_Колонки =
			Размер_Текста.Width + 4;




			DataGridView_Список_Вхождений.Columns[Индекс_Колонки].Width =
			Ширина_Колонки;
		}




		private
		void
		Установить_Ширину_Колонки_Количество()
		{
			const
			int
			Индекс_Колонки =
			2;




			int
			Наибольшая_Ширина_Текста_В_Колонке =
			this.Наибольшая_Ширина_Текста_В_Колонке(Индекс_Колонки);




			int
			Ширина_Колонки =
			Наибольшая_Ширина_Текста_В_Колонке + 8;




			DataGridView_Список_Вхождений.Columns[Индекс_Колонки].Width =
			Ширина_Колонки;
		}




		private
		void
		Установить_Ширину_Колонки_Дефис_1()
		{
			const
			int
			Индекс_Колонки =
			3;




			var
			Размер_Текста =
			TextRenderer.MeasureText
			(
				text:	"-",
				font:	DataGridView_Список_Вхождений.Font
			);




			int
			Ширина_Колонки =
			Размер_Текста.Width + 8;




			DataGridView_Список_Вхождений.Columns[Индекс_Колонки].Width =
			Ширина_Колонки;
		}




		private
		void
		Установить_Ширину_Колонки_Частота()
		{
			const
			int
			Индекс_Колонки =
			4;




			int
			Наибольшая_Ширина_Текста_В_Колонке =
			this.Наибольшая_Ширина_Текста_В_Колонке(Индекс_Колонки);




			int
			Ширина_Колонки =
			Наибольшая_Ширина_Текста_В_Колонке + 16;




			DataGridView_Список_Вхождений.Columns[Индекс_Колонки].Width =
			Ширина_Колонки;
		}




		/// <summary>
		/// Возвращает наибольшую ширину текста в колонке
		/// </summary>
		private
		int
		Наибольшая_Ширина_Текста_В_Колонке(int Индекс_Колонки)
		{
			int
			Наибольшая_Ширина_Текста =
			0;




			foreach (var Объект in DataGridView_Список_Вхождений.Rows)
			{
				if ((Объект is DataGridViewRow) == false)
				{
					throw
					new
					Exception("(Объект is DataGridViewRow) == false");
				}




				var
				Строка =
				Объект as DataGridViewRow;




				int
				Ширина_Текста =
				Ширина_Текста_В_Ячейке
				(
					Строка:				Строка,
					Индекс_Ячейки:		Индекс_Колонки
				);




				if (Ширина_Текста > Наибольшая_Ширина_Текста)
				{
					Наибольшая_Ширина_Текста =
					Ширина_Текста;
				}
			}




			return
			Наибольшая_Ширина_Текста;
		}




		/// <summary>
		/// Возвращает ширину текста в ячейке
		/// </summary>
		private
		static
		int
		Ширина_Текста_В_Ячейке
		(
			DataGridViewRow Строка,
			int Индекс_Ячейки
		)
		{
			if (Строка == null)
			{
				throw
				new
				Exception("Строка == null");
			}

			if (Индекс_Ячейки < 0 || Индекс_Ячейки >= Строка.Cells.Count)
			{
				throw
				new
				Exception($"Индекс_Ячейки ({Индекс_Ячейки}) < 0 || Индекс_Ячейки ({Индекс_Ячейки}) >= Строка.Cells.Count ({Строка.Cells.Count})");
			}




			var
			Ячейка =
			Строка.Cells[Индекс_Ячейки];




			if (Ячейка == null)
			{
				throw
				new
				Exception("Ячейка == null");
			}




			if (Ячейка.Value == null)
			{
				return
				0;
			}




			if ((Ячейка.Value is string) == false)
			{
				throw
				new
				Exception($"(Ячейка.Value is string) == false. Тип Ячейка.Value = {Ячейка.Value.GetType().FullName}.");
			}




			string
			Текст =
			Ячейка.Value as string;




			var
			Размер_Текста =
			TextRenderer.MeasureText
			(
				text:	Текст,
				font:	Ячейка.Style.Font
			);




			return
			Размер_Текста.Width;
		}
	}
}
