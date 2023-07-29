namespace Safe
{
	public
	static
	partial
	class
	Лицензия
	{
		private
		static
		string
		папка =
		null;




		/// <summary>
		/// Папка с лицензиями (без слэша на конце)
		/// </summary>
		private
		static
		string
		Папка
		{
			get
			{
				if (папка == null)
				{
					папка =
					$"{Утилиты.Процесс.Текущий.Папка_Исполнимого_Файла}\\Licenses";
				}




				return
				папка;
			}
		}
	}
}
