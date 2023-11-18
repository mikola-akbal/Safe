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
			Panel_Запись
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
					Запись =
					Workset.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					Запись.Имя = TextBox_Имя.Text.Полная_Копия();




					Отобразить();




					var
					TreeNode_Записи =
					Form_Главная.Компоненты.TreeView_Папки_И_Записи.Найти()?.Найти_TreeNode_Записи(Id_Записи);




					if (TreeNode_Записи == null)
					{
						return;
					}




					TreeNode_Записи.Text = TextBox_Имя.Text;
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
					Запись =
					Workset.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					Запись.Комментарий = TextBox_Комментарий.Text.Полная_Копия();




					Отобразить();
				}
			}
		}
	}
}
