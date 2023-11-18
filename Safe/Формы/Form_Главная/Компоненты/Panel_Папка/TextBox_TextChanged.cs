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
			Panel_Папка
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
					Папка =
					Workset.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно. Id_Папки = {Id_Папки}.");
					}




					Папка.Имя = TextBox_Имя.Text.Полная_Копия();




					Отобразить();




					var
					TreeNode_Папки =
					Form_Главная.Компоненты.TreeView_Папки_И_Записи.Найти()?.Найти_TreeNode_Папки(Id_Папки);




					if (TreeNode_Папки == null)
					{
						return;
					}




					TreeNode_Папки.Text = TextBox_Имя.Text;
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
					Папка =
					Workset.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно. Id_Папки = {Id_Папки}.");
					}




					Папка.Комментарий = TextBox_Комментарий.Text.Полная_Копия();




					Отобразить();
				}
			}
		}
	}
}
