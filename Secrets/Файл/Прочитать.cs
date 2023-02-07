using System.Text;
using System.IO;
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

			using (var Файловый_Поток = new FileStream(path: Путь,
													   mode: FileMode.Open,
													   access: FileAccess.Read,
													   share: FileShare.ReadWrite | FileShare.Delete,
													   bufferSize: 4096))
			{
				Содержимое_Файла = new byte[(int)Файловый_Поток.Length];

				Файловый_Поток.Read(Содержимое_Файла, 0, Содержимое_Файла.Length);
			}




			byte[] Байты_Json_Строки;

			using (var Зашифрованный_Пакет = new Зашифрованный_Пакет(Криптография.Зашифрованный_Пакет.Хэш.SHA512, Пароль))
			{
				Байты_Json_Строки = Зашифрованный_Пакет.Дешифровать(Содержимое_Файла);
			}




			string Json_Строка = Encoding.UTF8.GetString(Байты_Json_Строки);

			var Данные = new Данные();

			Данные.Установить_Из_Json_Строки(Json_Строка);

			return Данные;
		}
	}
}
