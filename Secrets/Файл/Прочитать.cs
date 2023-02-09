using System.Text;
using System.IO;
using Криптография;
using System;

namespace Секреты
{
	public static partial class Файл
	{
		/// <summary>
		/// Читает и возвращает Данные из Файла
		/// </summary>
		public static Данные Прочитать(string Пароль)
		{




// ВРЕМЕННО! Для единократного преобразования Версии 3 в Версию 4
Версия_3_В_Версию_4.Преобразовать(Пароль);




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




			// Программа и Хранилище с разными версиями Major несовместимы
			if (Программа.Версия.Major != Major)
			{
				throw new Exception($"Программа ({Программа.Версия.Major}.{Программа.Версия.Revision}) и Хранилище ({Major}) с разными версиями Major несовместимы");
			}

			/* Major Программы и Хранилища равны - т.е. текущий формат */




			byte[] Байты_Данных;

			using (var Зашифрованный_Пакет = new Зашифрованный_Пакет(Криптография.Зашифрованный_Пакет.Хэш.SHA256, Пароль))
			{
				Байты_Данных = Зашифрованный_Пакет.Дешифровать(Содержимое_Файла);
			}




			string Json_Строка = Encoding.UTF8.GetString(Байты_Json_Строки);

			var Данные = new Данные();

			Данные.Установить_Из_Json_Строки(Json_Строка);

			return Данные;
		}
	}
}
