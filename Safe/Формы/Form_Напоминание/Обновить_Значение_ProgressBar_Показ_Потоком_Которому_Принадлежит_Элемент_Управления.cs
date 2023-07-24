using System.Globalization;
using Формы;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Напоминание
	{
		private
		void
		Обновить_Значение_ProgressBar_Показ_Потоком_Которому_Принадлежит_Элемент_Управления()
		{
			double
			Прошло_Миллисекунд =
			(DateTime.UtcNow - Начало).TotalMilliseconds;




			int
			Значение =
			Math.Round
			(
				(Прошло_Миллисекунд / Время_Показа) * 100
			);




			if (Осталось_Миллисекунд > 0)
			{
				Текст =
				Осталось_Секунд.ToString("F1", CultureInfo.InvariantCulture);
			}
			else
			{
				Текст =
				String.Empty;
			}




			string
			Текущий_Текст =
			Label_Время.Получить_Свойство_Text_Потоком_Которому_Принадлежит_Элемент_Управления();




			if (Текст != Текущий_Текст)
			{
				Label_Время.Установить_Свойство_Text_Потоком_Которому_Принадлежит_Элемент_Управления(Текст);
			}
		}
	}
}
