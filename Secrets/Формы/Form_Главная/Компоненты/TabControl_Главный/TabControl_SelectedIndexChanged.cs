using System;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			TabControl_Главный
			{
				private
				void
				TabControl_SelectedIndexChanged(object sender, EventArgs e)
				{
					Выбранная_Закладка = SelectedIndex;
				}




				private
				static
				int
				Выбранная_Закладка = 1;
			}
		}
	}
}
