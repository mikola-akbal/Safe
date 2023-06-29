using System.Windows.Forms;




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
			TabPage_Файловые_Секреты
			{
				private
				void
				SplitContainer_SplitterMoved(object sender, SplitterEventArgs e)
				{
					if (SplitContainer_Файловые_Секреты.Width > 0)
					{
						SplitContainer_Splitter =
						(double)SplitContainer_Файловые_Секреты.SplitterDistance / (double)SplitContainer_Файловые_Секреты.Width;
					}
				}




				public
				static
				double
				SplitContainer_Splitter = 0.33;
			}
		}
	}
}
