using System.Collections.Concurrent;

namespace
Safe
{
	public
	static
	partial
	class
	Перевод
	{
		private
		static
		partial
		class
		English
		{
			private
			static
			ConcurrentDictionary<string, string>
			Создать_И_Заполнить()
			{
				var
				Словарь =
				new
				ConcurrentDictionary<string, string>
				(
					concurrencyLevel: -1,
					capacity: 1000
				);




				Словарь.TryAdd("Safe", "Safe");

				// Form_Выбор_Языка
				Словарь.TryAdd("Открыть Safe", "Open Safe");
				Словарь.TryAdd("Введите пароль:", "Enter password:");
				Словарь.TryAdd("Открыть", "Open");
				Словарь.TryAdd("Отмена", "Cancel");

				// Form_Главная
				Словарь.TryAdd("Файл", "File");
				Словарь.TryAdd("Сохранить", "Save");
				Словарь.TryAdd("Отменить изменения", "Cancel changes");
				Словарь.TryAdd("Закрыть", "Close");

				Словарь.TryAdd("Данные", "Data");
				Словарь.TryAdd("Добавить Корневую Папку", "Add Root Folder");
				Словарь.TryAdd("Добавить Корневую Запись", "Add Root Entry");
				Словарь.TryAdd("Свойства", "Properties");

				Словарь.TryAdd("Пароль", "Password");
				Словарь.TryAdd("Изменить пароль", "Change password");

				Словарь.TryAdd("Справка", "Help");
				Словарь.TryAdd("О программе", "About");

				Словарь.TryAdd("Сохранить?", "Save?");
				Словарь.TryAdd("Подтверждение", "Confirmation");

				Словарь.TryAdd("Сохранить перед закрытием?", "Save before closing?");
				Словарь.TryAdd("Вопрос", "Question");

				// Panel_Папка
				Словарь.TryAdd("Имя Папки:", "Name of Folder:");
				Словарь.TryAdd("Комментарий Папки:", "Comment of Folder:");

				// Panel_Запись
				Словарь.TryAdd("Имя Записи:", "Name of Entry:");
				Словарь.TryAdd("Комментарий Записи:", "Comment of Entry:");

				// TabPage_Строковые_Секреты
				Словарь.TryAdd("Строковые Секреты", "String Secrets");

				// TabPage_Файловые_Секреты
				Словарь.TryAdd("Файловые Секреты", "File Secrets");

				// TreeView_Строковые_Секреты
				Словарь.TryAdd("Добавить Строковый Секрет", "Add String Secret");
				Словарь.TryAdd("Новый Строковый Секрет", "New String Secret");

				// TreeView_Файловые_Секреты
				Словарь.TryAdd("Добавить Файловый Секрет", "Add File Secret");
				Словарь.TryAdd("Новый Файловый Секрет", "New File Secret");

				// Panel_Строковый_Секрет
				Словарь.TryAdd("Имя Строкового Секрета:", "Name of String Secret:");
				Словарь.TryAdd("Значение Строкового Секрета:", "Value of String Secret:");
				Словарь.TryAdd("Комментарий Строкового Секрета:", "Comment of String Secret:");
				Словарь.TryAdd("Сгенерировать пароль", "Generate password");
				Словарь.TryAdd("Удалить параметры генерирования пароля", "Remove password generation parameters");
				Словарь.TryAdd("Создать TOTP", "Create TOTP");
				Словарь.TryAdd("Подтверждение", "Confirmation");
				Словарь.TryAdd("Длина строки в кодировке Base32 должна быть кратна 8 символам", "The length of a Base32-encoded string must be a multiple of 8 characters");
				Словарь.TryAdd("Неправильная длина", "Wrong length");
				Словарь.TryAdd("Строка содержит символ не принадлежащий кодировке Base32", "String contains symbol that does not belong to encoding Base32");
				Словарь.TryAdd("Символ", "Symbol");

				// Panel_Файловый_Секрет
				Словарь.TryAdd("Имя Файлового Секрета:", "Name of File Secret:");
				Словарь.TryAdd("Имя Файла:", "Name of File:");
				Словарь.TryAdd("[Тело Файла]", "[File Content]");
				Словарь.TryAdd("Значение Файлового Секрета:", "Value of File Secret:");
				Словарь.TryAdd("Комментарий Файлового Секрета:", "Comment of File Secret:");
				Словарь.TryAdd("Сохранить на диск", "Save to Disk");
				Словарь.TryAdd("Загрузить в Safe", "Load into Safe");
				Словарь.TryAdd("Удалить файл?", "Delete file?");
				Словарь.TryAdd("Подтверждение", "Confirmation");

				// Form_Сообщение
				Словарь.TryAdd("OK", "OK");
				Словарь.TryAdd("Да", "Yes");
				Словарь.TryAdd("Нет", "No");
				Словарь.TryAdd("Отмена", "Cancel");

				// TreeNode_Строковый_Секрет
				Словарь.TryAdd("Удалить Строковый Секрет", "Remove String Secret");
				Словарь.TryAdd("Подтверждение", "Confirmation");

				// TreeNode_Файловый_Секрет
				Словарь.TryAdd("Удалить Файловый Секрет", "Remove File Secret");
				Словарь.TryAdd("Подтверждение", "Confirmation");

				// Form_Генерирование_Пароля
				Словарь.TryAdd("Генерирование пароля", "Generate password");
				Словарь.TryAdd("Длина пароля:", "Password length:");
				Словарь.TryAdd("Алфавит", "Alphabet");
				Словарь.TryAdd("OK", "OK");
				Словарь.TryAdd("Отмена", "Cancel");
				Словарь.TryAdd("Укажите длину пароля", "Set length of password");
				Словарь.TryAdd("Ошибка", "Error");
				Словарь.TryAdd("Укажите непустой алфавит", "Set aphabet");

				// TreeNode_Запись
				Словарь.TryAdd("Создать копию Записи", "Create copy of Entry");
				Словарь.TryAdd("Переместить Запись", "Move Entry");
				Словарь.TryAdd("Удалить Запись", "Delete Entry");

				// TreeNode_Папка
				Словарь.TryAdd("Добавить Вложенную Папку", "Add Child Folder");
				Словарь.TryAdd("Добавить Вложенную Запись", "Add Child Entry");
				Словарь.TryAdd("Создать копию Папки", "Create copy of Folder");
				Словарь.TryAdd("Переместить Папку", "Move Folder");
				Словарь.TryAdd("Удалить Папку", "Delete Folder");

				// Form_Изменение_Пароля
				Словарь.TryAdd("Изменение пароля", "Change password");
				Словарь.TryAdd("Текущий пароль:", "Current password:");
				Словарь.TryAdd("Новый пароль:", "New password:");
				Словарь.TryAdd("Подтверждение:", "Confirmation:");
				Словарь.TryAdd("Изменить", "Change");
				Словарь.TryAdd("Отмена", "Cancel");
				Словарь.TryAdd("Неправильный текущий пароль", "Incorrect current password");
				Словарь.TryAdd("Ошибка", "Error");
				Словарь.TryAdd("Новый пароль и подтверждение не совпадают", "New password and confirmation do not match");
				Словарь.TryAdd("Новый пароль совпадает с текущим", "New password is the same as current password");
				Словарь.TryAdd("Пароль изменён!", "Password Changed!");
				Словарь.TryAdd("Информация", "Information");

				// Form_Выбор_Папки
				Словарь.TryAdd("Выберите Папку", "Choose Folder");
				Словарь.TryAdd("OK", "OK");
				Словарь.TryAdd("Отмена", "Cancel");

				// Form_О_Программе
				Словарь.TryAdd("О программе Safe", "About Safe");
				Словарь.TryAdd("ОК", "OK");
				Словарь.TryAdd("Версия Программы:", "Program Version:");
				Словарь.TryAdd("Версия Файла:", "File Version:");
				Словарь.TryAdd("Хэш пароля:", "Password Hash:");
				Словарь.TryAdd("Шифрование:", "Encryption:");

				// Form_Свойства
				Словарь.TryAdd("Свойства", "Properties");
				Словарь.TryAdd("OK", "OK");
				Словарь.TryAdd("Метрика", "Metric");
				Словарь.TryAdd("Значение", "Value");
				Словарь.TryAdd("Время сохранения:", "Save Time:");
				Словарь.TryAdd("Размер Файла:", "File Size:");
				Словарь.TryAdd("Версия Файла:", "File Version:");
				Словарь.TryAdd("Количество Папок:", "Number of Folders:");
				Словарь.TryAdd("Количество Записей:", "Number of Entries:");
				Словарь.TryAdd("Количество Строковых Секретов:", "Number of String Secrets:");
				Словарь.TryAdd("Количество Файловых Секретов:", "Number of File Secrets:");
				Словарь.TryAdd("Размер строк:", "String size:");
				Словарь.TryAdd("Суммарный размер всех строк", "Total string size");
				Словарь.TryAdd("Размер файлов:", "Size of files:");
				Словарь.TryAdd("Суммарный размер всех файлов", "Total size of files");

				// TreeView_Папки_И_Записи
				Словарь.TryAdd("Новая Корневая Запись", "New Root Entry");
				Словарь.TryAdd("Новая Корневая Папка", "New Root Folder");




				return
				Словарь;
			}
		}
	}
}
