namespace Формы
{
	/// <summary>
	/// Расширение ProgressLane
	/// </summary>
	public
	static
	class
	Расширение_ProgressLane
	{
		/// <summary>
		/// Получает свойство Значение потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		int
		Получить_Свойство_Значение_Потоком_Которому_Принадлежит_Элемент_Управления(this ProgressLane ProgressLane)
		{
			if (ProgressLane.InvokeRequired)
			{
				return
				(int)
				ProgressLane.Invoke
				(
					new Func<int>
					(
						()
						=>
						ProgressLane.Значение
					)
				);
			}
			else
			{
				return
				ProgressLane.Значение;
			}
		}




		/// <summary>
		/// Устанавливает свойство Значение потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_Значение_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this ProgressLane ProgressLane,
			int Значение
		)
		{
			if (ProgressLane.InvokeRequired)
			{
				ProgressLane.Invoke
				(
					new Action
					(
						()
						=>
						ProgressLane.Значение =
						Значение
					)
				);
			}
			else
			{
				ProgressLane.Значение =
				Значение;
			}
		}
	}
}
