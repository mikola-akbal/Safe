namespace Формы
{
	public
	partial
	class
	ProgressLane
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
				if (value >= максимум)
				{
					throw
					new
					ArgumentException($"value ({value}) >= максимум ({максимум})");
				}

				if (value > значение)
				{
					throw
					new
					ArgumentException($"value ({value}) > значение ({значение})");
				}




				минимум =
				value;




				Invalidate();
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
				if (value <= минимум)
				{
					throw
					new
					ArgumentException($"value ({value}) <= минимум ({минимум})");
				}

				if (value < значение)
				{
					throw
					new
					ArgumentException($"value ({value}) < значение ({значение})");
				}




				максимум =
				value;




				Invalidate();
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




				Invalidate();
			}
		}
	}
}
