namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private void Вывести_Последнее_Сохранение()
		{
			Метка_Последнего_Сохранения.Text = $"Последнее сохранение {Изменяемые_Данные.Последнее_Сохранение.ToLocalTime().ToString("yyyy.MM.dd HH:mm:ss")}";
		}
	}
}
