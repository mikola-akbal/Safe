namespace
Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		static
		Form_Главная
		Единственный_Экземпляр = null;




		/// <summary>
		/// Возвращает Form_Главная.
		/// Если Form_Главная не существует, возвращает null.
		/// </summary>
		/// 
		/// <remarks>
		/// Можно вызывать любым потоком
		/// </remarks>
		public
		static
		Form_Главная
		Найти()
		{
			return
			Единственный_Экземпляр;
		}
	}
}
