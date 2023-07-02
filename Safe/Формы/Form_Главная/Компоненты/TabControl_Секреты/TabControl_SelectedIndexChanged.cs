using System;




namespace Сейф.Формы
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
			TabControl_Секреты
			{
				private
				void
				TabControl_SelectedIndexChanged(object sender, EventArgs e)
				{
					Выбранная_Закладка =
					SelectedIndex;
				}




				/// <summary>
				/// Закладка, выбранная в TabControl "Секреты"
				/// </summary>
				public
				static
				int
				Выбранная_Закладка
				{ get; set; } =
				0;
			}
		}
	}
}
