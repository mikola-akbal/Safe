namespace Safe.Формы
{
	public
	partial
	class
	Form_Напоминание
	{
		/// <summary>
		/// Если Лицензия недействительна, отображает, с некоторой вероятностью,
		/// форму напоминания о покупке Лицензии
		/// </summary>
		public
		static
		void
		Напоминание()
		{
			if (Лицензия.Действительна == true)
			{
				return;
			}





		}
	}
}
