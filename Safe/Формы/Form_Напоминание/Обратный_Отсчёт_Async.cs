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
				Обновить_Текст_Button_OK_Потоком_Которому_Принадлежит_Элемент_Управления();




				double
				Осталось_Миллисекунд =
				(Конец - DateTime.UtcNow).TotalMilliseconds;




				if (Осталось_Миллисекунд <= 0)
				{

				}
			}
		}
	}
}
