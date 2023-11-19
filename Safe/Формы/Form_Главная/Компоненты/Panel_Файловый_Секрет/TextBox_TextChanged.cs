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
			Panel_Файловый_Секрет
			{
				private
				void
				TextBox_Имя_TextChanged(object sender, EventArgs e)
				{
					if (Отображение)
					{
						return;
					}




					var
					Файловый_Секрет =
					Workset.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Имя = TextBox_Имя.Text.Полная_Копия();




					Отобразить();




					var
					TreeNode_Файлового_Секрета =
					Компоненты.TreeView_Файловые_Секреты.Найти()?.Найти_TreeNode_Файлового_Секрета(Id_Файлового_Секрета);




					if (TreeNode_Файлового_Секрета == null)
					{
						return;
					}




					TreeNode_Файлового_Секрета.Text = TextBox_Имя.Text;
				}




				private
				void
				TextBox_Имя_Файла_TextChanged(object sender, EventArgs e)
				{
					if (Отображение)
					{
						return;
					}




					var
					Файловый_Секрет =
					Workset.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Имя_Файла = TextBox_Имя_Файла.Text.Полная_Копия();




					Отобразить();
				}




				private
				void
				TextBox_Комментарий_TextChanged(object sender, EventArgs e)
				{
					if (Отображение)
					{
						return;
					}




					var
					Файловый_Секрет =
					Workset.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Комментарий = TextBox_Комментарий.Text.Полная_Копия();




					Отобразить();
				}
			}
		}
	}
}
