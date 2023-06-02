using System.Drawing;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private
		void
		Вывести_Папку(Папка Папка)
		{
			var Узел_Папки = Поле_Данных.Nodes.Add(Папка.Имя);

			Узел_Папки.Tag = Папка;

			Узел_Папки.ForeColor = Color.Navy;




			Установить_Контекстное_Меню_Папки(Папка);




			foreach (var Запись in Папка.Записи)
			{
				Вывести_Запись(Узел_Папки, Запись);
			}
		}
	}
}
