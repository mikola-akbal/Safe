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
			TreeView_Папки_И_Записи
			{
				public
				partial
				class
				TreeNode_Запись
				{
					public
					void
					Отобразить(Сущности.Запись Запись)
					{
						if (Запись == null)
						{
							throw
							new
							ArgumentNullException($"Запись == null");
						}




						Text = Запись.Имя;

						Установить_Контекстное_Меню(Запись);
					}
				}
			}
		}
	}
}
