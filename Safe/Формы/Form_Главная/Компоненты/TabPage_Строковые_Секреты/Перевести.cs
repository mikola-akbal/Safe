namespace
Safe.Формы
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
			TabPage_Строковые_Секреты
			{
				public
				void
				Перевести()
				{
					SuspendLayout();

					Отобразить();

					TreeView_Строковые_Секреты.Перевести();

					foreach(var Control in SplitContainer_Строковые_Секреты.Panel2.Controls)
					{
						if (Control is Panel_Строковый_Секрет)
						{
							var
							Panel_Строковый_Секрет =
							Control as Panel_Строковый_Секрет;

							Panel_Строковый_Секрет.Перевести();
						}
					}

					ResumeLayout(false);
					PerformLayout();
				}
			}
		}
	}
}
