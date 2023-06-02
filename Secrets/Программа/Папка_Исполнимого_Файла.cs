using System;
using System.IO;
using System.Windows.Forms;




namespace Секреты
{
	public
	static
	partial
	class
	Программа
	{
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
				return Path.GetDirectoryName(Application.ExecutablePath);
			}
		}
	}
}
