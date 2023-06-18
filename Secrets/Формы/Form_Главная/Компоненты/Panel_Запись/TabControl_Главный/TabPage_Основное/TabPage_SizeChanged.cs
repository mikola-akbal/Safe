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
						/// Обработчик события "SizeChanged"
						/// </summary>
						private
						void
						TabPage_SizeChanged(object sender, EventArgs e)
						{
							TextBox_Имя.Width = Width - TextBox_Имя.Left - 5;

							TextBox_Комментарий.Width = Width - TextBox_Комментарий.Left - 5;
						}
					}
				}
			}
		}
	}
}
