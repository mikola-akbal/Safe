using System;




namespace Секреты.Компоненты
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
