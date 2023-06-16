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
				/// <summary>
				/// Возвращает Form_Главная, которой принадлежит этот TreeView_Папки_И_Записи.
				/// Всегда не равен null.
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
