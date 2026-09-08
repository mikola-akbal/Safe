namespace
Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		Form_Главная()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;

			Перевести();

			Единственный_Экземпляр = this;

			Восстановить_Положения_Размеры_Выбор();

			TreeView_Папки_И_Записи.Отобразить();
		}
	}
}
