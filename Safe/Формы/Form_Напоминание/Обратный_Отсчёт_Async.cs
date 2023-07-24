using Формы;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Напоминание
	{
		private
		async
		Task
		Обратный_Отсчёт_Async()
		{
			while (true)
			{
				double
				Осталось_Миллисекунд =
				(Конец - DateTime.UtcNow).TotalMilliseconds;




				if (Осталось_Миллисекунд <= 0)
				{
					ProgressBar_Показ.Установить_Свойство_Visible_Потоком_Которому_Принадлежит_Элемент_Управления(false);

					Button_OK.Установить_Свойство_Visible_Потоком_Которому_Принадлежит_Элемент_Управления(true);

					return;
				}




				Обновить_Значение_ProgressBar_Показ_Потоком_Которому_Принадлежит_Элемент_Управления();




				await
				Task.Delay(50);
			}
		}
	}
}
