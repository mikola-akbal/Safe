namespace Secrets
{
	/// <summary>
	/// Шифрование, используемое при хранении в файле
	/// </summary>
	public static class Шифрование
	{
		private static string Поле_Пароля;

		/// <summary>
		/// Пароль шифрования
		/// </summary>
		public static string Пароль
		{
			get
			{
				return Поле_Пароля;
			}
		}

		/// <summary>
		/// Изменить пароль
		/// </summary>
		/// 
		/// <param name="Новый_Пароль">Новый пароль</param>
		public static void Изменить_Пароль(string Новый_Пароль)
		{
			Поле_Пароля = Новый_Пароль;
			Состояние.Modified = true;
			Состояние.UpdateListBox();
		}

		/// <summary>
		/// Установить пароль
		/// </summary>
		/// 
		/// <param name="Пароль">Пароль</param>
		public static void Установить_Пароль(string Пароль)
		{
			Поле_Пароля = Пароль;
		}
	}
}
