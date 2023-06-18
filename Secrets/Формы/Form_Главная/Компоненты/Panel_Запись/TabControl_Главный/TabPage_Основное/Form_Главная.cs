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
					TabPage_Основное
					{
						/// <summary>
						/// Возвращает Form_Главная.
						/// Всегда не равна null.
						/// В случае ошибки выбрасывает исключение.
						/// </summary>
						public
						Form_Главная
						Form_Главная
						{
							get
							{
								var
								Form =
								FindForm();




								if (Form == null)
								{
									throw
									new
									Exception($"Form == null - так быть не должно");
								}

								if (!(Form is Form_Главная))
								{
									throw
									new
									Exception($"Form не является Form_Главная - так быть не должно");
								}




								var
								Form_Главная =
								Form as Form_Главная;




								return
								Form_Главная;
							}
						}
					}
				}
			}
		}
	}
}
