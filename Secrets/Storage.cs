using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using EmmiSoft.Cryptography;
using Newtonsoft.Json;

namespace Secrets
{
	/* Формат файла-хранилища:

		|  Зашифрованный Initial  |      Массив со сжатым хранилищем      |  <- SHA256 хэш Initial и незашифрованного, но сжатого массива |
		|         16 байт         |            кратно 16 байтам           |                            32 байта                           |

	 * Шифруем с помощью AES Random Delta.
	 * Первые 16 байт файла - это зашифрованный Initial (который меняецца в каждой сессии шифрования).
	 * Всё, что за ним следует, весь остаток файла, - это зашифрованное сообщение
	 * 
	 * Пользователь вводит пароль, из пароля вычисляецца SHA2-512 хэш, это 64 байта,
	 * Вторая половина этого хэша при-XOR-иваецца к первой
	 * Получившаяся первая половина хэша являюцца ключом шифрования для AES256.
	 * 
	 * Шифруемая Json-строка превращаецца в массив байтов. Этот массив сжимаецца с помощью Gzip,
	 * после чего дополняецца до длины, кратной 16 байтам.
	 * После этого вычисляецца хэш SHA2-256 Initial и этого массива и кладецца в самом конце.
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

				var SelectedEntry = EntriesListBox.SelectedItem as Entry;

				/* Удалять напрямую из EntriesListBox.Items не могу,
				 * поскольку нарушаецца итератор
				 * 
				 * Формируем список элементов, которые нужно удалить
				*/
				var RemoveList = new List<Entry>();

				foreach (Entry Entry in EntriesListBox.Items)
				{
					bool Remove = false;

					/* Если список не содержит такого элемента - элемент был удалён,
					 * то удаляем его из ListBox-а
					*/
					if (!List.Contains(Entry))
					{
						Remove = true;
					}
					/* Если имя элемента отбрасываецца фильтром
					*/
					else if (!Entry.Name.Contains(FilterTextBox.Text))
					{
						/* И этот элемент не являецца выбранным,
						*/
						if (Entry != SelectedEntry)
						{
							/* Тоже удаляем его из ListBox-а
							*/
							Remove = true;
						}
					}

					if (Remove)
					{
						if (!RemoveList.Contains(Entry))
						{
							RemoveList.Add(Entry);
						}
					}
				}

				/* Теперь удаляем эти элементы из списка
				*/
				foreach (var Entry in RemoveList)
				{
					EntriesListBox.Items.Remove(Entry);
				}

				/* Теперь добавляем элементы, которые появились
				 * 
				 * Проходим по списку
				*/
				foreach (var Entry in List)
				{
					/* Если имя соотвецтвует фильтру
					*/
					if (Entry.Name.Contains(FilterTextBox.Text))
					{
						/* Если такого элемента ещё нет в ListBox-е
						*/
						if (!EntriesListBox.Items.Contains(Entry))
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

					/* Берём 64-байтный хэш SHA512
					*/
					byte[] SHA512Hash = EmmiSoft.Cryptography.SHA512.Hash(PasswordField);

					/* Вторую половину хэша при-XOR-иваем к первой
					*/
					unsafe
					{
						fixed (byte * SHA512HashPointer = SHA512Hash)
						{
							for (int Index = 0; Index < 4; Index++)
							{
								*((UInt64 *)SHA512HashPointer + Index) ^= *((UInt64 *)SHA512HashPointer + Index + 4);
							}
						}
					}

					/* Первую половину хэша считаем ключом шифрования AES256
					*/
					AES256Key = new byte[32];
					Array.Copy(SHA512Hash, 0, AES256Key, 0, 32);

					Modified = true;

					Entries.UpdateListBox();
				}
			}

			/* Генерируемый из пароля ключ шифрования
			 * 
			 * 32 байта ключа шифрования для AES256RandomDelta
			*/
			public static byte[] AES256Key;
		}

		/* Файл-хранилище
		*/
		public static class File
		{
			/* Имя файла-хранилища
			*/
			private const string Path = "Secrets.encrypted";

			/* Сохранить элементы хранилища на диск с использованием текущих ключей шифрования
			*/
			public static void Save()
			{
				byte[] JsonBytes = Encoding.UTF8.GetBytes(Entries.Json);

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

				byte[] singleUniquePacket;
				using (var singleuniquepacket = new SingleUniquePacket(Encryption.AES256Key, SingleUniquePacket.Hash.SHA512))
				{
					singleUniquePacket = singleuniquepacket.Encrypt(Compressed);
				}

				using (var FileStream = new FileStream(Path, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					using (var BinaryWriter = new BinaryWriter(FileStream))
					{
						BinaryWriter.Write(singleUniquePacket);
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
				Error
			}

			/* Открыть хранилище из файла с использованием текущих ключей шифрования
			*/
			public static OpenResult Open()
			{
				byte[] FileContent;

				using (var FileStream = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.None))
				{
					using (var BinaryReader = new BinaryReader(FileStream))
					{
						FileContent = BinaryReader.ReadBytes((int)FileStream.Length);
					}
				}

				byte[] Compressed;
				using (var singleUniquePacket = new SingleUniquePacket(Encryption.AES256Key, SingleUniquePacket.Hash.SHA512))
				{
					try
					{
						Compressed = singleUniquePacket.Decrypt(FileContent);
					}
					catch (CryptographicException)
					{
						return OpenResult.Error;
					}
				}

				using (var CompressedArrayMemoryStream = new MemoryStream(Compressed))
				{
					using (var DecompressedMemoryStream = new MemoryStream())
					{
						using (var GZipStream = new GZipStream(CompressedArrayMemoryStream, CompressionMode.Decompress))
						{
							GZipStream.CopyTo(DecompressedMemoryStream);
						}

						Entries.Json = Encoding.UTF8.GetString(DecompressedMemoryStream.GetBuffer());
					}
				}

				Modified = false;

				return OpenResult.Success;
			}
		}
	}
}
