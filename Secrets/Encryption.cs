namespace Secrets
{
	/// <summary>
	/// Шифрование, используемое при хранении в файле
	/// </summary>
	public static class Encryption
	{
		private static string PasswordField;

		/// <summary>
		/// Пароль шифрования
		/// </summary>
		public static string Password
		{
			get
			{
				return PasswordField;
			}
		}

		/// <summary>
		/// Изменить пароль
		/// </summary>
		/// 
		/// <param name="NewPassword">Новый пароль</param>
		public static void ChangePassword(string NewPassword)
		{
			PasswordField = NewPassword;
			Storage.Modified = true;
			Storage.Entries.UpdateListBox();
		}

		/// <summary>
		/// Установить пароль
		/// </summary>
		/// 
		/// <param name="Password">Пароль</param>
		public static void SetPassword(string Password)
		{
			PasswordField = Password;
		}
	}
}
