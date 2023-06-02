using System;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private
		void
		Выбрать_Папку(Папка Папка)
		{
			var Узел_Папки = this.Узел_Папки(Папка);

			Поле_Данных.SelectedNode = Узел_Папки;
		}
	}
}
