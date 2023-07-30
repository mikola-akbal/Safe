namespace Safe
{
	public
	static
	partial
	class
	Лицензия
	{
		private
		static
		bool?
		действительна =
		null;




		/// <summary>
		/// Возвращает bool - действительна ли Лицензия для этого компьютера
		/// </summary>
		public
		static
		bool
		Действительна
		{
			get
			{
				if (действительна == null)
				{
					try
					{
						действительна =
						Определить_Действительность();
					}
					// Пока приложение в промежуточном коде, и Native AOT для Windows Forms не работает,
					// обрабатываем следующую ошибку.
					// Если сборка "System.Management", которая нужна для получения данных материнской платы,
					// оказалась удалена - возникает это исключение.
					// В этом случае отмечаем, что лицензия недействительна, и отправляем исключение дальше.
					// 
					// Имя типа = FileNotFoundException
					// Сообщение = Could not load file or assembly 'System.Management, Version=7.0.0.2,
					// Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'.Не удается найти указанный файл.
					// Источник = Safe
					// Метод, создавший исключение = Void Получить_Данные()
					// Трассировка стека = at Утилиты.Материнская_Плата.Получить_Данные()
					// at Утилиты.Материнская_Плата.get_Производитель() in C: \Users\Mikola\Desktop\Projects\Safe\Safe\Библиотеки\Утилиты\Материнская_Плата.cs:line 37
					catch (FileNotFoundException)
					{
						действительна =
						false;




						throw;
					}
				}




				return
				(bool)действительна;
			}
		}
	}
}
