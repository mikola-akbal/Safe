using System.Text;
using System.IO;
using Криптография;
using System;




namespace Сейф.Версия_4
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Читает и возвращает Данные из Файла
		/// </summary>
		public static Данные Прочитать(string Пароль)
		{
			byte[] Содержимое_Файла;

			using (var Файловый_Поток = new FileStream(path: Путь,
													   mode: FileMode.Open,
													   access: FileAccess.Read,
													   share: FileShare.ReadWrite | FileShare.Delete,
													   bufferSize: 4096))
			{
				Содержимое_Файла = new byte[(int)Файловый_Поток.Length];

				Файловый_Поток.Read(Содержимое_Файла, 0, Содержимое_Файла.Length);
			}




			int Смещение = 0;

			int Major = Неотрицательный_Int32.Прочитать(Содержимое_Файла, ref Смещение);




			if (Major != 4)
			{
				throw new Exception($"Major ({Major}) != 4");
			}




			byte[] Байты_Данных;

			using (var Зашифрованный_Пакет = new Зашифрованный_Пакет("SHA256", Пароль))
			{
				Байты_Данных = Зашифрованный_Пакет.Дешифровать(Содержимое_Файла, Смещение, Содержимое_Файла.Length - Смещение);
			}




			var Данные = Версия_4.Данные.Прочитать(Байты_Данных);

			return Данные;
		}
	}
}
