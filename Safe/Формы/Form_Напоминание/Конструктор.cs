namespace Safe.Формы
{
	public
	partial
	class
	Form_Напоминание
	{
		/// <param name="Время_Показа">Время показа Form "Напоминание" в миллисекундах</param>
		private
		Form_Напоминание(Int32 Время_Показа)
		{
			InitializeComponent();




			// На всякий случай

			if (Время_Показа < 0)
			{
				Время_Показа = 0;
			}




			this.Время_Показа =
			Время_Показа;




			Начало =
			DateTime.UtcNow;




			Конец =
			Начало.AddMilliseconds(Время_Показа);




			Обновить_Значение_ProgressLane_Показ_Потоком_Которому_Принадлежит_Элемент_Управления();




			Task.Run(Обратный_Отсчёт_Async);
		}
	}
}
