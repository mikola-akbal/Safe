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
		Português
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
				Словарь.TryAdd("Открыть Safe", "Abrir Safe");
				Словарь.TryAdd("Введите пароль:", "Digite a senha:");
				Словарь.TryAdd("Открыть", "Abrir");
				Словарь.TryAdd("Отмена", "Cancelar");

				// Form_Главная
				Словарь.TryAdd("Файл", "Ficheiro");
				Словарь.TryAdd("Сохранить", "Guardar");
				Словарь.TryAdd("Отменить изменения", "Cancelar alterações");
				Словарь.TryAdd("Закрыть", "Fechar");

				Словарь.TryAdd("Данные", "Dados");
				Словарь.TryAdd("Добавить Корневую Папку", "Adicionar Pasta Raiz");
				Словарь.TryAdd("Добавить Корневую Запись", "Adicionar Entrada Raiz");
				Словарь.TryAdd("Свойства", "Propriedades");

				Словарь.TryAdd("Пароль", "Senha");
				Словарь.TryAdd("Изменить пароль", "Alterar senha");

				Словарь.TryAdd("Справка", "Ajuda");
				Словарь.TryAdd("О программе", "Sobre");

				Словарь.TryAdd("Сохранить?", "Guardar?");
				Словарь.TryAdd("Подтверждение", "Confirmação");

				Словарь.TryAdd("Сохранить перед закрытием?", "Guardar antes de fechar?");
				Словарь.TryAdd("Вопрос", "Pergunta");

				// Panel_Папка
				Словарь.TryAdd("Имя Папки:", "Nome da Pasta:");
				Словарь.TryAdd("Комментарий Папки:", "Comentário da Pasta:");

				// Panel_Запись
				Словарь.TryAdd("Имя Записи:", "Nome da Entrada:");
				Словарь.TryAdd("Комментарий Записи:", "Comentário da Entrada:");

				// TabPage_Строковые_Секреты
				Словарь.TryAdd("Строковые Секреты", "Segredos de Cadeia");

				// TabPage_Файловые_Секреты
				Словарь.TryAdd("Файловые Секреты", "Segredos de Arquivo");

				// TreeView_Строковые_Секреты
				Словарь.TryAdd("Добавить Строковый Секрет", "Adicionar Segredo de Cadeia");
				Словарь.TryAdd("Новый Строковый Секрет", "Novo Segredo de Cadeia");

				// TreeView_Файловые_Секреты
				Словарь.TryAdd("Добавить Файловый Секрет", "Adicionar Segredo de Arquivo");
				Словарь.TryAdd("Новый Файловый Секрет", "Novo Segredo de Arquivo");

				// Panel_Строковый_Секрет
				Словарь.TryAdd("Имя Строкового Секрета:", "Nome do Segredo de Cadeia:");
				Словарь.TryAdd("Значение Строкового Секрета:", "Valor do Segredo de Cadeia:");
				Словарь.TryAdd("Комментарий Строкового Секрета:", "Comentário do Segredo de Cadeia:");
				Словарь.TryAdd("Сгенерировать пароль", "Gerar palavra-passe");
				Словарь.TryAdd("Удалить параметры генерирования пароля", "Remover opções de geração de senha");
				Словарь.TryAdd("Создать TOTP", "Criar TOTP");
				Словарь.TryAdd("Подтверждение", "Confirmação");
				Словарь.TryAdd("Длина строки в кодировке Base32 должна быть кратна 8 символам", "O comprimento de uma string codificada em Base32 deve ser um múltiplo de 8 caracteres");
				Словарь.TryAdd("Неправильная длина", "Comprimento incoreto");
				Словарь.TryAdd("Строка содержит символ не принадлежащий кодировке Base32", "Linha contém símbolo que não pertence á codigo Base32");
				Словарь.TryAdd("Символ", "Símbolo");

				// Panel_Файловый_Секрет
				Словарь.TryAdd("Имя Файлового Секрета:", "Nome do Segredo de Arquivo:");
				Словарь.TryAdd("Имя Файла:", "Nome do Arquivo:");
				Словарь.TryAdd("[Тело Файла]", "[Conteúdo do Arquivo]");
				Словарь.TryAdd("Значение Файлового Секрета:", "Valor do Segredo de Arquivo:");
				Словарь.TryAdd("Комментарий Файлового Секрета:", "Comentário do Segredo de Arquivo:");
				Словарь.TryAdd("Сохранить на диск", "Guardar no Disco");
				Словарь.TryAdd("Загрузить в Safe", "Carregar no Safe");
				Словарь.TryAdd("Удалить файл?", "Remover Arquivo?");
				Словарь.TryAdd("Подтверждение", "Confirmação");

				// Form_Сообщение
				Словарь.TryAdd("OK", "OK");
				Словарь.TryAdd("Да", "Sim");
				Словарь.TryAdd("Нет", "Não");
				Словарь.TryAdd("Отмена", "Cancelar");

				// TreeNode_Строковый_Секрет
				Словарь.TryAdd("Удалить Строковый Секрет", "Remover Segredo de Cadeia");
				Словарь.TryAdd("Подтверждение", "Confirmação");

				// TreeNode_Файловый_Секрет
				Словарь.TryAdd("Удалить Файловый Секрет", "Remover Segredo de Arquivo");
				Словарь.TryAdd("Подтверждение", "Confirmação");

				// Form_Генерирование_Пароля
				Словарь.TryAdd("Генерирование пароля", "Geração de Senha");
				Словарь.TryAdd("Длина пароля:", "Comprimento:");
				Словарь.TryAdd("Алфавит", "Alfabeto");
				Словарь.TryAdd("OK", "OK");
				Словарь.TryAdd("Отмена", "Cancelar");
				Словарь.TryAdd("Укажите длину пароля", "Especifique o comprimento da senha");
				Словарь.TryAdd("Ошибка", "Erro");
				Словарь.TryAdd("Укажите непустой алфавит", "Especifique alphabeto");

				// TreeNode_Запись
				Словарь.TryAdd("Создать копию Записи", "Criar Cópia da Entrada");
				Словарь.TryAdd("Переместить Запись", "Mover Entrada");
				Словарь.TryAdd("Удалить Запись", "Remover Entrada");

				// TreeNode_Папка
				Словарь.TryAdd("Добавить Вложенную Папку", "Adicionar Pasta Filha");
				Словарь.TryAdd("Добавить Вложенную Запись", "Adicionar Entrada Filha");
				Словарь.TryAdd("Создать копию Папки", "Criar Cópia da Pasta");
				Словарь.TryAdd("Переместить Папку", "Mover Pasta");
				Словарь.TryAdd("Удалить Папку", "Remover Pasta");

				// Form_Изменение_Пароля
				Словарь.TryAdd("Изменение пароля", "Alterar Senha");
				Словарь.TryAdd("Текущий пароль:", "Senha Atual:");
				Словарь.TryAdd("Новый пароль:", "Nova Senha:");
				Словарь.TryAdd("Подтверждение:", "Confirmação:");
				Словарь.TryAdd("Изменить", "Alterar");
				Словарь.TryAdd("Отмена", "Cancelar");
				Словарь.TryAdd("Неправильный текущий пароль", "Senha Atual Incorreta");
				Словарь.TryAdd("Ошибка", "Erro");
				Словарь.TryAdd("Новый пароль и подтверждение не совпадают", "Nova Senha e Confirmação não coincidem");
				Словарь.TryAdd("Новый пароль совпадает с текущим", "Nova Senha é igual à Senha Atual");
				Словарь.TryAdd("Пароль изменён!", "Senha Alterada!");
				Словарь.TryAdd("Информация", "Informação");

				// Form_Выбор_Папки
				Словарь.TryAdd("Выберите Папку", "Escolher Pasta");
				Словарь.TryAdd("OK", "OK");
				Словарь.TryAdd("Отмена", "Cancelar");

				// Form_О_Программе
				Словарь.TryAdd("О программе Safe", "Sobre o Safe");
				Словарь.TryAdd("ОК", "OK");
				Словарь.TryAdd("Версия Программы:", "Versão do Programa:");
				Словарь.TryAdd("Версия Файла:", "Versão do Arquivo:");
				Словарь.TryAdd("Хэш пароля:", "Hash da Senha:");
				Словарь.TryAdd("Шифрование:", "Criptografia:");

				// Form_Свойства
				Словарь.TryAdd("Свойства", "Propriedades");
				Словарь.TryAdd("OK", "OK");
				Словарь.TryAdd("Метрика", "Métrica");
				Словарь.TryAdd("Значение", "Valor");
				Словарь.TryAdd("Время сохранения:", "Tempo de Salvamento:");
				Словарь.TryAdd("Размер Файла:", "Tamanho do Arquivo:");
				Словарь.TryAdd("Версия Файла:", "Versão do Arquivo:");
				Словарь.TryAdd("Количество Папок:", "Número de Pastas:");
				Словарь.TryAdd("Количество Записей:", "Número de Entradas:");
				Словарь.TryAdd("Количество Строковых Секретов:", "Número de Segredos de Cadeia:");
				Словарь.TryAdd("Количество Файловых Секретов:", "Número de Segredos de Arquivo:");
				Словарь.TryAdd("Размер строк:", "Tamanho das Cadeias:");
				Словарь.TryAdd("Суммарный размер всех строк", "Tamanho Total das Cadeias");
				Словарь.TryAdd("Размер файлов:", "Tamanho dos Arquivos:");
				Словарь.TryAdd("Суммарный размер всех файлов", "Tamanho Total dos Arquivos");

				// TreeView_Папки_И_Записи
				Словарь.TryAdd("Новая Корневая Запись", "Nova Entrada Raiz");
				Словарь.TryAdd("Новая Корневая Папка", "Nova Pasta Raiz");




				return
				Словарь;
			}
		}
	}
}
