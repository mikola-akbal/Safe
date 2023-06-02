using System;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private void Выбрать_Запись(Запись Запись)
		{
			var Узел_Записи = this.Узел_Записи(Запись);

			Поле_Данных.SelectedNode = Узел_Записи;
		}
	}
}
