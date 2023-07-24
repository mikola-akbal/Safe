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
					Button_OK.Установить_Свойство_Text_Потоком_Которому_Принадлежит_Элемент_Управления("OK");

					Button_OK.Установить_Свойство_Enabled_Потоком_Которому_Принадлежит_Элемент_Управления(true);

					return;
				}




				Обновить_Текст_Button_OK_Потоком_Которому_Принадлежит_Элемент_Управления();




				await
				Task.Delay(100);
			}
		}
	}
}
