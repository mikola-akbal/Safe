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
							/// <summary>
							/// TreeNode "Строковый Секрет"
							/// </summary>
							private
							partial
							class
							TreeNode_Строковый_Секрет : TreeNode
							{
								/// <summary>
								/// Id Строкового Секрета
								/// </summary>
								public
								readonly
								Guid
								Id_Строкового_Секрета;
							}
						}
					}
				}
			}
		}
	}
}
