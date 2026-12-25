using System.Text;




namespace
Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Строковый_Секрет
			{
				private
				void
				Создать_TOTP()
				{
					var
					Строковый_Секрет =
					Safe.Workset.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);

					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					string
					TOTP;

					try
					{
						TOTP =
						Криптография.TOTP.Сгенерировать(Строковый_Секрет.Значение);
					}
					catch (Exception Exception)
					{
						var
						Строитель_Строки =
						new
						StringBuilder();




						Строитель_Строки.Append(Перевод.Получить("Возникло следующее исключение") + ":\r\n\r\n");

						Строитель_Строки.Append($"Type = {Exception.GetType().Name}\r\n");

						Строитель_Строки.Append($"Message = {Exception.Message}\r\n");




						var
						Текст =
						Строитель_Строки.ToString();




						Form_Сообщение.Показать_Диалог
						(
							Родительский_Объект:	this,
							Текст:					Текст,
							Заголовок:				Перевод.Получить("Ошибка"),
							Кнопки:					Кнопки.OK,
							Иконка:					Properties.Resources.Ошибка_50
						);




						return;
					}




					Form_TOTP.Отобразить(TOTP);
				}
			}
		}
	}
}
