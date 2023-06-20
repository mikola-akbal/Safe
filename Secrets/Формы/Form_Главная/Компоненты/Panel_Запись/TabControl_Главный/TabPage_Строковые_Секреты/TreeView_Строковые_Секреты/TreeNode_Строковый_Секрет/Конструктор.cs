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
			Panel_Запись
			{
				private
				partial
				class
				TabControl_Главный
				{
					private
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						TreeView_Строковые_Секреты
						{
							private
							partial
							class
							TreeNode_Строковый_Секрет
							{
								public
								TreeNode_Строковый_Секрет(Guid Id_Строкового_Секрета)
								{
									this.Id_Строкового_Секрета = Id_Строкового_Секрета;




									ImageKey = "Строковый_Секрет";

									SelectedImageKey = "Строковый_Секрет";

									StateImageKey = "Строковый_Секрет";




									Отобразить();

									Установить_Контекстное_Меню();
								}
							}
						}
					}
				}
			}
		}
	}
}
