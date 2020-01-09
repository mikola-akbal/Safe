using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Text;
using Newtonsoft.Json;

namespace Secrets
{
	/* Формат файла-хранилища:

		|  Зашифрованный Initial  |  SHA256 хэш незашифрованного, но сжатого массива -> |      Массив со сжатым хранилищем      |
		|         16 байт         |                       32 байта                      |            кратно 16 байтам           |

	 * Шифруем с помощью AES Random Delta.
	 * Первые 16 байт файла - это зашифрованный Initial (который меняецца в каждой сессии шифрования).
	 * Всё, что за ним следует, весь остаток файла, - это зашифрованное сообщение
	 * 
	 * Пользователь вводит пароль, из пароля вычисляецца SHA2-256 хэш, это 32 байта,
	 * которые и являюцца ключом шифрования для AES256.
	 * 
	 * Шифруемая Json-строка превращаецца в массив байтов. Этот массив сжимаецца с помощью Gzip,
	 * после чего дополняецца до длины, кратной 16 байтам.
	 * После этого вычисляецца хэш SHA2-256 этого массива и кладецца перед ним.
	 * Этот хэш при дешифровке используецца для проверки правильности введённого пароля и целостности.
	 * После этого, шифруецца.
	*/
	public static class Storage
	{
		/* Флаг, показывающий, что в хранилище есть изменения - либо в элементах, либо изменился пароль
		 * Т.е., чтобы внесённые изменения не потерялись, нужно выполнить сохранение в файл
		*/
		public static bool Modified { get; set; }

		/* Элементы хранилища
		*/
		public static class Entries
		{
			/* Аутентичное хранилище
			*/
			public static List<Entry> List { get; set; }

			/* Все элементы хранилища как строка в формате Json
			 * В открытом (дешифрованном) несжатом виде
			*/
			public static string Json
			{
				get
				{
					return JsonConvert.SerializeObject(List, Formatting.Indented);
				}
				set
				{
					List = JsonConvert.DeserializeObject<List<Entry>>(value);

					Modified = true;

					UpdateListBox();
				}
			}

			/* Новая запись
			*/
			public static void New()
			{
				var NewEntry = new Entry();

				NewEntry.Id = Guid.NewGuid().ToString();
				NewEntry.Name = "Nova";

				List.Add(NewEntry);
				Modified = true;
				UpdateListBox();
				Select(NewEntry);
			}

			public static void Remove(Entry Entry)
			{
				List.Remove(Entry);
				Modified = true;
				UpdateListBox();
			}

			public static void UpdateListBox()
			{
				/* Если MainForm ещё не создана
				*/
				if (MainForm.Instance == null)
				{
					return;
				}

				var EntriesListBox = MainForm.Instance.EntriesListBox;
				var FilterTextBox = MainForm.Instance.FilterTextBox;

				EntriesListBox.BeginUpdate();

				/* Непонятно как обновить имя, отображаемое в ListBox-е
				 * В связанном объекте оно обновилось, но в ListBox-е, всё равно, старое
				 * 
				 * Удаляю все элементы, кроме выбранного, и добавляю их снова
				*/

				var SelectedEntry = EntriesListBox.SelectedItem as Entry;

				var RemoveList = new List<Entry>();

				foreach (Entry Entry in EntriesListBox.Items)
				{
					/* Все, кроме выбранного
					*/
					if (Entry != SelectedEntry)
					{
						if (!RemoveList.Contains(Entry))
						{
							RemoveList.Add(Entry);
						}
					}
				}

				/* Удаляем эти элементы из списка
				*/
				foreach (var Entry in RemoveList)
				{
					EntriesListBox.Items.Remove(Entry);
				}

				/* Добавляем элементы
				*/
				foreach (var Entry in List)
				{
					/* Если имя соотвецтвует фильтру
					*/
					if (Entry.Name.ToLower().Contains(FilterTextBox.Text.ToLower()))
					{
						/* Если это не выбранный элемент - который не удалялся
						*/
						if (Entry != SelectedEntry)
						{
							EntriesListBox.Items.Add(Entry);
						}
					}
				}

				if (Modified)
				{
					EntriesListBox.BackColor = Color.LightPink;
				}
				else
				{
					EntriesListBox.BackColor = Color.LightGreen;
				}

				EntriesListBox.EndUpdate();
			}

			public static void Select(Entry Entry)
			{
				/* Если MainForm ещё не создана
				*/
				if (MainForm.Instance == null)
				{
					return;
				}

				var EntriesListBox = MainForm.Instance.EntriesListBox;

				EntriesListBox.SelectedItem = Entry;
			}
		}

		/* Шифрование, используемое при хранении в файле
		*/
		public static class Encryption
		{
			private static string PasswordField;

			/* Пароль - свойство, которое устанавливает пользователь
			*/
			public static string Password
			{
				get
				{
					return PasswordField;
				}
				set
				{
					PasswordField = value;

					/* Генерируем из пароля ключи шифрования */
					AES.Key = SHA256.Hash(Password);
					AES256.KeyExpansion(AES.Key, out AES.Expansion, out AES.InverseExpansion);

					Modified = true;

					Entries.UpdateListBox();
				}
			}

			/* Генерируемые из пароля ключи шифрования
			*/
			public static class AES
			{
				/* 32 байта хэша SHA2-256 от строки пароля - это ключ шифрования для AES256 Random Delta
				*/
				public static byte[] Key;

				/* Расширение и обратное расширение ключа для раундов шифрования AES
				*/
				public static byte[] Expansion;
				public static byte[] InverseExpansion;
			}
		}

		/* Файл-хранилище
		*/
		public static class File
		{
			/* Имя файла-хранилища
			*/
			private const string Path = "Secrets.aes";

			/* Сохранить элементы хранилища на диск с использованием текущих ключей шифрования
			*/
			public static void Save()
			{
				byte[] JsonBytes = Encoding.Unicode.GetBytes(Entries.Json);

				byte[] CompressedArray;

				using (var JsonMemoryStream = new MemoryStream(JsonBytes))
				{
					using (var CompressedMemoryStream = new MemoryStream())
					{
						using (var GZipStream = new GZipStream(CompressedMemoryStream, CompressionMode.Compress))
						{
							JsonMemoryStream.CopyTo(GZipStream);
						}

						CompressedArray = CompressedMemoryStream.GetBuffer();
					}
				}

				byte[] CompressedArrayMultipleTo16 = MakeArrayMultipleTo16(CompressedArray);

				byte[] CompressedArrayMultipleTo16Hash = SHA256.Hash(CompressedArrayMultipleTo16);

				byte[] Together = new byte[CompressedArrayMultipleTo16Hash.Length + CompressedArrayMultipleTo16.Length];

				CompressedArrayMultipleTo16Hash.CopyTo(Together, 0);
				CompressedArrayMultipleTo16.CopyTo(Together, CompressedArrayMultipleTo16Hash.Length);

				byte[] Initial;
				byte[] Encrypted;
				AES256.EncryptRandomDelta(out Initial, Together, Encryption.AES.Expansion, out Encrypted);

				using (var FileStream = new FileStream(Path, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					using (var BinaryWriter = new BinaryWriter(FileStream))
					{
						BinaryWriter.Write(Initial);
						BinaryWriter.Write(Encrypted);
					}
				}

				Modified = false;

				Entries.UpdateListBox();

				/* Если MainForm ещё не создана
				*/
				if (MainForm.Instance == null)
				{
					return;
				}

				MainForm.Instance.NameTextBox.Modified = false;
				MainForm.Instance.LoginTextBox.Modified = false;
				MainForm.Instance.PasswordTextBox.Modified = false;
				MainForm.Instance.EmailTextBox.Modified = false;
				MainForm.Instance.SerialTextBox.Modified = false;
				MainForm.Instance.PhoneTextBox.Modified = false;
				MainForm.Instance.URLTextBox.Modified = false;
				MainForm.Instance.InfoTextBox.Modified = false;
			}

			/* Существует ли файл хранилища?
			*/
			public static bool Exists()
			{
				if (System.IO.File.Exists(Path))
				{
					return true;
				}

				return false;
			}

			/* Создать пустое хранилище с пустым паролем
			*/
			public static void Create()
			{
				Encryption.Password = "";
				Entries.List = new List<Entry>();
				Save();
			}

			public enum OpenResult
			{
				Success,
				WrongPassword
			}

			/* Открыть хранилище из файла с использованием текущих ключей шифрования
			*/
			public static OpenResult Open()
			{
				byte[] EntireFile;

				using (var FileStream = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.None))
				{
					using (var BinaryReader = new BinaryReader(FileStream))
					{
						EntireFile = BinaryReader.ReadBytes((int)FileStream.Length);
					}
				}

				var Initial = new byte[16];
				var Encrypted = new byte[EntireFile.Length - 16];

				Array.Copy(EntireFile, 0, Initial, 0, 16);
				Array.Copy(EntireFile, 16, Encrypted, 0, EntireFile.Length - 16);

				byte[] Decrypted;
				AES256.DecryptRandomDelta(Initial, Encrypted, Encryption.AES.InverseExpansion, out Decrypted);

				var CompressedArrayMultipleTo16Hash = new byte[32];
				var CompressedArrayMultipleTo16 = new byte[Encrypted.Length - 32];

				Array.Copy(Decrypted, 0, CompressedArrayMultipleTo16Hash, 0, 32);
				Array.Copy(Decrypted, 32, CompressedArrayMultipleTo16, 0, Encrypted.Length - 32);

				var HashOfDecryptedCompressedArrayMultipleTo16 = SHA256.Hash(CompressedArrayMultipleTo16);

				bool HashesAreEqual = true;
				for (int Index = 0; Index < 32; Index++)
				{
					if (HashOfDecryptedCompressedArrayMultipleTo16[Index] != CompressedArrayMultipleTo16Hash[Index])
					{
						HashesAreEqual = false;
						break;
					}
				}

				if (!HashesAreEqual)
				{
					return OpenResult.WrongPassword;
				}

				byte[] CompressedArray = RestoreFromArrayMultipleTo16(CompressedArrayMultipleTo16);

				using (var CompressedArrayMemoryStream = new MemoryStream(CompressedArray))
				{
					using (var DecompressedMemoryStream = new MemoryStream())
					{
						using (var GZipStream = new GZipStream(CompressedArrayMemoryStream, CompressionMode.Decompress))
						{
							GZipStream.CopyTo(DecompressedMemoryStream);
						}

						Entries.Json = Encoding.Unicode.GetString(DecompressedMemoryStream.GetBuffer());
					}
				}

				Modified = false;

				return OpenResult.Success;
			}

			/* Дополнить массив до длины, кратной 16
			 * Дополняем в конце нулевыми байтами
			 * В последний байт кладём количество добавленных байтов
			 * Это позволит удалить их при обратном преобразовании
			*/
			private static byte[] MakeArrayMultipleTo16(byte[] Array)
			{
				int TrailingCount = 16 - Array.Length % 16; // 1...16
				byte[] Trailing = new byte[TrailingCount];
				Trailing[TrailingCount - 1] = (byte)TrailingCount;

				byte[] Together = new byte[Array.Length + TrailingCount];

				Array.CopyTo(Together, 0);
				Trailing.CopyTo(Together, Array.Length);

				return Together;
			}

			/* Функция, обратная MakeArrayMultipleTo16()
			 * Массив байтов с длиной, кратной 16 байтам, преобразуецца в строку
			 * Дополняющие байты удаляюцца 
			*/
			private static byte[] RestoreFromArrayMultipleTo16(byte[] Array)
			{
				int TrailingCount = Array[Array.Length - 1];
				System.Array.Resize(ref Array, Array.Length - TrailingCount);
				return Array;
			}
		}
	}
}
