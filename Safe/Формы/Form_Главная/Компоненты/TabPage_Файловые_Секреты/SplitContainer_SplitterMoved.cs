using System.Windows.Forms;




namespace Safe.Формы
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
						Splitter =
						(double)SplitContainer_Файловые_Секреты.SplitterDistance /
						(double)SplitContainer_Файловые_Секреты.Width;
					}
				}




				/// <summary>
				/// Splitter в TabPage "Файловые секреты"
				/// </summary>
				public
				static
				double
				Splitter
				{ get; set; } =
				0.33;
			}
		}
	}
}
