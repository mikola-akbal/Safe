using System;
using Секреты.Компоненты;
using Секреты.Сущности;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		static
		void
		Отобразить_Запись
		(
			TreeNode_Запись Узел_Записи,
			Запись Запись
		)
		{
			if (Узел_Записи == null)
			{
				throw
				new
				ArgumentNullException($"Узел_Записи == null");
			}

			if (Запись == null)
			{
				throw
				new
				ArgumentNullException($"Запись == null");
			}




			Узел_Записи.Text = Запись.Имя;
		}
	}
}
