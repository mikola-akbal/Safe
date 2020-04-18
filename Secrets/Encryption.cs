using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Secrets
{
	/// <summary>
	/// Шифрование, используемое при хранении в файле
	/// </summary>
	public static class Encryption
	{
		private static string PasswordField;

		/// <summary>
		/// Пароль - свойство, которое устанавливает пользователь
		/// </summary>
		public static string Password
		{
			get
			{
				return PasswordField;
			}
			set
			{
				PasswordField = value;

				Storage.Modified = true;

				Storage.Entries.UpdateListBox();
			}
		}
	}
}
