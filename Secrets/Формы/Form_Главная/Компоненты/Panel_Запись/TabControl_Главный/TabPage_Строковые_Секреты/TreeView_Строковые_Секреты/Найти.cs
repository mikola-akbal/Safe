using System;
using System.Windows.Forms;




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
					public
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						TreeView_Строковые_Секреты
						{
							/// <summary>
							/// Возвращает TreeView_Строковые_Секреты.
							/// Если TreeView_Строковые_Секреты не существует, возвращает null.
							/// </summary>
							public
							static
							TreeView_Строковые_Секреты
							Найти()
							{
								var
								Form_Главная =
								Секреты.Формы.Form_Главная.Найти();




								if (Form_Главная == null)
								{
									return
									null;
								}




								if (Form_Главная.SplitContainer_Главный.Panel2.Controls.Count != 1)
								{
									return
									null;
								}




								var
								Control_0 =
								Form_Главная.SplitContainer_Главный.Panel2.Controls[0];




								if ((Control_0 is Panel_Запись) == false)
								{
									return
									null;
								}




								var
								Panel_Запись =
								Control_0 as Panel_Запись;




								return
								Panel_Запись.TabControl_Главный_.TabPage_Строковые_Секреты_.TreeView_Строковые_Секреты_;
							}
						}
					}
				}
			}
		}
	}
}
