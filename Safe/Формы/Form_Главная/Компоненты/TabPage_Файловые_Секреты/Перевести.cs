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
			TabPage_Файловые_Секреты
			{
				public
				void
				Перевести()
				{
					SuspendLayout();

					Отобразить();

					TreeView_Файловые_Секреты.Перевести();

					foreach (var Control in SplitContainer_Файловые_Секреты.Panel2.Controls)
					{
						if (Control is Panel_Файловый_Секрет)
						{
							var
							Panel_Файловый_Секрет =
							Control as Panel_Файловый_Секрет;

							Panel_Файловый_Секрет.Перевести();
						}
					}

					ResumeLayout(false);
					PerformLayout();
				}
			}
		}
	}
}
