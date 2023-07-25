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
				Обновить_Значение_ProgressLane_Показ_Потоком_Которому_Принадлежит_Элемент_Управления();




				double
				Осталось_Миллисекунд =
				(Конец - DateTime.UtcNow).TotalMilliseconds;




				if (Осталось_Миллисекунд <= 0)
				{
					//await
					//Task.Delay(200);

					Panel_Напоминание.Вызвать_SuspendLayout_Потоком_Которому_Принадлежит_Элемент_Управления();

					ProgressLane_Показ.Установить_Свойство_Visible_Потоком_Которому_Принадлежит_Элемент_Управления(false);

					Button_OK.Установить_Свойство_Visible_Потоком_Которому_Принадлежит_Элемент_Управления(true);

					Panel_Напоминание.Вызвать_ResumeLayout_Потоком_Которому_Принадлежит_Элемент_Управления();

					return;
				}




				await
				Task.Delay(200);
			}
		}
	}
}
