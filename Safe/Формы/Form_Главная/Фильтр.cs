namespace Сейф.Формы
{
	public
	partial
	class
	Form_Главная
	{
		/// <summary>
		/// Возвращает Фильтр, установленный в Form "Главная".
		/// Возвращает null, если Form "Главная" не существует.
		/// </summary>
		public
		static
		string
		Фильтр()
		{
			var
			Form_Главная =
			Сейф.Формы.Form_Главная.Найти();




			if (Form_Главная == null)
			{
				return
				null;
			}




			string
			Фильтр =
			Form_Главная.TextBox_Фильтр.Text;




			return
			Фильтр;
		}
	}
}
