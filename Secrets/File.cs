using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.IO.Compression;
using Криптография;

namespace Secrets
{
	/// <summary>
	/// Файл-хранилище
	/// </summary>
	public static class File
	{
		// Имя файла-хранилища
		private static readonly string Name = Программа.ExecutableDirectory + "\\Secrets.encrypted";

		/// <summary>
		/// Сохранить элементы хранилища на диск с использованием текущих ключей шифрования
		/// </summary>
		public static void Save()
		{
			Data.LastSave = DateTime.Now;

			byte[] JsonBytes = Encoding.UTF8.GetBytes(Data.GetJson());

			byte[] Compressed;

			using (var JsonMemoryStream = new MemoryStream(JsonBytes))
			{
				using (var CompressedMemoryStream = new MemoryStream())
				{
					using (var GZipStream = new GZipStream(CompressedMemoryStream, CompressionMode.Compress))
					{
						JsonMemoryStream.CopyTo(GZipStream);
					}

					Compressed = CompressedMemoryStream.GetBuffer();
				}
			}

			byte[] Пакет;
			using (var Одиночный_Уникальный_Пакет = new Одиночный_Уникальный_Пакет(Encryption.Password))
			{
				Пакет = Одиночный_Уникальный_Пакет.Зашифровать(Compressed);
			}

			using (var FileStream = new FileStream(Name, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				using (var BinaryWriter = new BinaryWriter(FileStream))
				{
					BinaryWriter.Write(Пакет);
				}
			}

			State.Modified = false;

			State.UpdateListBox();
			State.UpdateLastSave();

			// Если Главная_Форма ещё не создана
			if (Главная_Форма.Instance == null)
			{
				return;
			}

			Главная_Форма.Instance.NameTextBox.Modified = false;
			Главная_Форма.Instance.LoginTextBox.Modified = false;
			Главная_Форма.Instance.PasswordTextBox.Modified = false;
			Главная_Форма.Instance.EmailTextBox.Modified = false;
			Главная_Форма.Instance.SerialTextBox.Modified = false;
			Главная_Форма.Instance.PhoneTextBox.Modified = false;
			Главная_Форма.Instance.URLTextBox.Modified = false;
			Главная_Форма.Instance.InfoTextBox.Modified = false;
		}

		/// <summary>
		/// Существует ли файл хранилища?
		/// </summary>
		public static bool Exists()
		{
			if (System.IO.File.Exists(Name))
			{
				return true;
			}

			return false;
		}

		/// <summary>
		/// Создать пустое хранилище с пустым паролем
		/// </summary>
		public static void Create()
		{
			Encryption.SetPassword("");
			Data.Entries = new List<Entry>();
			Save();
		}

		/// <summary>
		/// Открыть хранилище из файла с использованием текущих ключей шифрования
		/// </summary>
		public static void Open()
		{
			byte[] FileContent;

			using (var FileStream = new FileStream(Name, FileMode.Open, FileAccess.Read, FileShare.None))
			{
				using (var BinaryReader = new BinaryReader(FileStream))
				{
					FileContent = BinaryReader.ReadBytes((int)FileStream.Length);
				}
			}

			byte[] Compressed;
			using (var Одиночный_Уникальный_Пакет = new Одиночный_Уникальный_Пакет(Encryption.Password))
			{
				Compressed = Одиночный_Уникальный_Пакет.Дешифровать(FileContent);
			}

			string Json;
			using (var CompressedArrayMemoryStream = new MemoryStream(Compressed))
			{
				using (var DecompressedMemoryStream = new MemoryStream())
				{
					using (var GZipStream = new GZipStream(CompressedArrayMemoryStream, CompressionMode.Decompress))
					{
						GZipStream.CopyTo(DecompressedMemoryStream);
					}

					Json = Encoding.UTF8.GetString(DecompressedMemoryStream.GetBuffer());
				}
			}

			Data.SetJson(Json);
		}
	}
}
