using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Text;
using EmmiSoft.Cryptography;
using Newtonsoft.Json;

namespace Secrets
{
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
					else if (!Entry.Name.ToLower().Contains(FilterTextBox.Text.ToLower()))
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

					Modified = true;

					Entries.UpdateListBox();
				}
			}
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
				using (var singleuniquepacket = new SingleUniquePacket(Encryption.Password))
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

			/* Открыть хранилище из файла с использованием текущих ключей шифрования
			*/
			public static void Open()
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
				using (var singleUniquePacket = new SingleUniquePacket(Encryption.Password))
				{
					Compressed = singleUniquePacket.Decrypt(FileContent);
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
			}
		}
	}
}
