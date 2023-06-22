using System;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		partial
		class
		Компоненты
		{
			public
			partial
			class
			GroupBox_Значение_Строкового_Секрета
			{
				public
				void
				Отобразить()
				{
					var
					Строковый_Секрет =
					Секреты.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					TextBox_Значение.Text = Типы.Строка.Полная_Копия(Строковый_Секрет.Значение);




					if (Строковый_Секрет.Генерирование_Пароля != null)
					{
						Button_Генерирование_Пароля.Image = Properties.Resources.Зелёные_Нули_И_Единицы_16;
					}
					else
					{
						Button_Генерирование_Пароля.Image = Properties.Resources.Серые_Нули_И_Единицы_16;
					}
				}
			}
		}
	}
}
