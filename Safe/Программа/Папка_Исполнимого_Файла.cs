namespace Сейф
{
	public
	static
	partial
	class
	Программа
	{
		private
		static
		string?
		папка_исполнимого_файла =
		null;




		/// <summary>
		/// Возвращает папку исполнимого файла (без слэша на конце)
		/// </summary>
		public
		static
		string
		Папка_Исполнимого_Файла
		{
			get
			{
				if (папка_исполнимого_файла == null)
				{
					папка_исполнимого_файла =
					Path.GetDirectoryName(Application.ExecutablePath)!;
				}




				return
				папка_исполнимого_файла;
			}
		}
	}
}
