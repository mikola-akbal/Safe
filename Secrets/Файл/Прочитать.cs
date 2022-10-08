using System.Text;
using System.IO;
using System.IO.Compression;
using Криптография;

namespace Секреты
{
	public static partial class Файл
	{
		/// <summary>
		/// Читает и возвращает Данные из Файла
		/// </summary>
		public static Данные Прочитать(string Пароль)
		{
			byte[] Содержимое_Файла;

			using (var Файловый_Поток = new FileStream(Путь,
					FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete,
					bufferSize: 4096))
			{
				Содержимое_Файла = new byte[(int)Файловый_Поток.Length];

				Файловый_Поток.Read(Содержимое_Файла, 0, Содержимое_Файла.Length);
			}

			byte[] Сжатые_Байты_Json_Строки;

			using (var Зашифрованный_Пакет = new Зашифрованный_Пакет(Криптография.Зашифрованный_Пакет.Хэш.SHA512, Пароль))
			{
				Сжатые_Байты_Json_Строки = Зашифрованный_Пакет.Дешифровать(Содержимое_Файла);
			}

			byte[] Разжатые_Байты_Json_Строки;

			using (var Поток_Сжатых_Байтов_Json_Строки = new MemoryStream(Сжатые_Байты_Json_Строки))
			{
				using (var Разжатый_Поток_Памяти = new MemoryStream())
				{
					using (var GZipStream = new GZipStream(Поток_Сжатых_Байтов_Json_Строки, CompressionMode.Decompress))
					{
						GZipStream.CopyTo(Разжатый_Поток_Памяти);
					}

					Разжатые_Байты_Json_Строки = Разжатый_Поток_Памяти.ToArray();
				}
			}

			string Json_Строка = Encoding.UTF8.GetString(Разжатые_Байты_Json_Строки);

			var Данные = new Данные();

			Данные.Установить_Из_Json_Строки(Json_Строка);

			return Данные;
		}
	}
}
