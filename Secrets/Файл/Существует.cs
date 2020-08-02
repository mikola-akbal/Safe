using System.IO;

namespace Секреты
{
	public static partial class Файл
	{
		/// <summary>
		/// Существует ли файл?
		/// </summary>
		public static bool Существует()
		{
			if (File.Exists(Путь))
			{
				return true;
			}

			return false;
		}
	}
}
