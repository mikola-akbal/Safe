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
					Path.GetDirectoryName(Application.ExecutablePath);




					if (папка_исполнимого_файла == null)
					{
						throw
						new
						Exception("папка_исполнимого_файла == null - так быть не должно");
					}
				}




				return
				папка_исполнимого_файла;
			}
		}
	}
}
