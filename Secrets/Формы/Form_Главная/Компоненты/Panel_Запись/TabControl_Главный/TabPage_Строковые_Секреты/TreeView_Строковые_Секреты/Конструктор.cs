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
							public
							TreeView_Строковые_Секреты(Guid Id_Записи)
							{
								this.Id_Записи = Id_Записи;




								SuspendLayout();




								Отобразить();

								Установить_Контекстное_Меню();




								Dock = DockStyle.Fill;

								ImageList = Изображения;

								ShowRootLines = false;

								ShowLines = false;

								AfterSelect += new TreeViewEventHandler(TreeView_AfterSelect);

								TabIndex = 0;




								ResumeLayout(false);
							}
						}
					}
				}
			}
		}
	}
}
