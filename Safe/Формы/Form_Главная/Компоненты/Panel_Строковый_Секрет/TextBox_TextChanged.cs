namespace Safe.Формы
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
				TextBox_Имя_TextChanged(object sender, EventArgs e)
				{
					if (Отображение)
					{
						return;
					}




					Form_Напоминание.Напоминание();




					var
					Строковый_Секрет =
					Safe.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					Строковый_Секрет.Имя = TextBox_Имя.Text.Полная_Копия();




					var
					TreeNode_Строкового_Секрета =
					Компоненты.TreeView_Строковые_Секреты.Найти()?.Найти_TreeNode_Строкового_Секрета(Id_Строкового_Секрета);




					if (TreeNode_Строкового_Секрета == null)
					{
						return;
					}




					TreeNode_Строкового_Секрета.Text = TextBox_Имя.Text;
				}




				private
				void
				TextBox_Значение_TextChanged(object sender, EventArgs e)
				{
					if (Отображение)
					{
						return;
					}




					// Здесь отображать Form "Напоминание" не надо




					var
					Строковый_Секрет =
					Safe.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					Строковый_Секрет.Значение = TextBox_Значение.Text.Полная_Копия();
				}




				private
				void
				TextBox_Комментарий_TextChanged(object sender, EventArgs e)
				{
					if (Отображение)
					{
						return;
					}




					Form_Напоминание.Напоминание();




					var
					Строковый_Секрет =
					Safe.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					Строковый_Секрет.Комментарий = TextBox_Комментарий.Text.Полная_Копия();
				}
			}
		}
	}
}
