using System;
using System.Windows.Forms;
using Секреты.Сущности;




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
							void
							Добавить_Строковый_Секрет()
							{
								var
								Запись =
								Секреты.Данные.Изменяемые.Найти_Запись(Id_Записи);




								if (Запись == null)
								{
									throw
									new
									Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
								}




								var
								Строковый_Секрет =
								new Строковый_Секрет();




								Строковый_Секрет.Id =
								Секреты.Данные.Изменяемые.Новый_Id();

								Строковый_Секрет.Имя = "Новый строковый секрет";




								Запись.Строковые_Секреты.Add(Строковый_Секрет);




								Отобразить();
							}
						}
					}
				}
			}
		}
	}
}
