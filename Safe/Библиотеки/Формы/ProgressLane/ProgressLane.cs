namespace Формы
{
	/// <summary>
	/// ProgressLane
	/// </summary>
	public
	partial
	class
	ProgressLane : Control
	{
		private
		int
		минимум =
		0;




		/// <summary>
		/// Минимальное Значение
		/// </summary>
		public
		int
		Минимум
		{
			get
			{
				return
				минимум;
			}

			set
			{
				if (value > максимум)
				{
					throw
					new
					ArgumentException($"value ({value}) > максимум ({максимум})");
				}

				if (value > значение)
				{
					throw
					new
					ArgumentException($"value ({value}) > значение ({значение})");
				}




				минимум =
				value;
			}
		}




		private
		int
		максимум =
		100;




		/// <summary>
		/// Максимальное Значение
		/// </summary>
		public
		int
		Максимум
		{
			get
			{
				return
				максимум;
			}

			set
			{
				if (value < минимум)
				{
					throw
					new
					ArgumentException($"value ({value}) < минимум ({минимум})");
				}

				if (value < значение)
				{
					throw
					new
					ArgumentException($"value ({value}) < значение ({значение})");
				}




				максимум =
				value;
			}
		}




		private
		int
		значение =
		0;




		/// <summary>
		/// Значение
		/// </summary>
		public
		int
		Значение
		{
			get
			{
				return
				значение;
			}

			set
			{
				if (value < минимум)
				{
					throw
					new
					ArgumentException($"value ({value}) < минимум ({минимум})");
				}

				if (value > максимум)
				{
					throw
					new
					ArgumentException($"value ({value}) > максимум ({максимум})");
				}




				значение =
				value;
			}
		}




		/// <summary>
		/// Цвет границы
		/// </summary>
		public
		Color
		Цвет_Границы
		{ get; set; } =
		Color.FromArgb(0xAD, 0xAD, 0xAD); // Цвет границы плоской кнопки




		/// <summary>
		/// Цвет полосы
		/// </summary>
		public
		Color
		Цвет_Полосы
		{ get; set; } =
		Color.LawnGreen;




		/// <summary>
		/// Цвет фона
		/// </summary>
		public
		Color
		Цвет_Фона
		{ get; set; } =
		Color.FromArgb(0xE1, 0xE1, 0xE1); // Цвет фона плоской кнопки
	}
}
