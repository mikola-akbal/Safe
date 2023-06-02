using System.Drawing;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private void Подсветка_Записи_В_Форме(Запись Запись)
		{
			if (Запись == null)
			{
				return;
			}




			Color Цвет;

			if (Изменена_Ли_Запись(Запись))
			{
				Цвет = Цвет_Есть_Изменения;
			}
			else
			{
				Цвет = Поле_Данных.BackColor;
			}




			var Узел_Записи = this.Узел_Записи(Запись);

			Узел_Записи.BackColor = Цвет;
		}
	}
}
