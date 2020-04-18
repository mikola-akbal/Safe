using System;
using System.Collections.Generic;
using System.Drawing;
using Newtonsoft.Json;

namespace Secrets
{
	/// <summary>
	/// Состояние
	/// </summary>
	public static class State
	{
		/// <summary>
		/// Флаг, показывающий, что в хранилище есть изменения - либо в элементах, либо изменился пароль.
		/// Т.е., чтобы внесённые изменения не потерялись, нужно выполнить сохранение в файл.
		/// </summary>
		public static bool Modified { get; set; }

		/// <summary>
		/// Элементы хранилища
		/// </summary>
		public static class Entries
		{
			/// <summary>
			/// Аутентичное хранилище
			/// </summary>
			public static List<Entry> List { get; set; }

			/// <summary>
			/// Все элементы хранилища как строка в формате Json.
			/// В открытом (дешифрованном) несжатом виде.
			/// </summary>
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

			/// <summary>
			/// Новая запись
			/// </summary>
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
				// Если MainForm ещё не создана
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
					// Если имя элемента отбрасываецца фильтром
					else if (!Entry.Name.ToLower().Contains(FilterTextBox.Text.ToLower()))
					{
						// И этот элемент не являецца выбранным,
						if (Entry != SelectedEntry)
						{
							// Тоже удаляем его из ListBox-а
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

				// Теперь удаляем эти элементы из списка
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
					// Если имя соотвецтвует фильтру
					if (Entry.Name.Contains(FilterTextBox.Text))
					{
						// Если такого элемента ещё нет в ListBox-е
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
				// Если MainForm ещё не создана
				if (MainForm.Instance == null)
				{
					return;
				}

				var EntriesListBox = MainForm.Instance.EntriesListBox;

				EntriesListBox.SelectedItem = Entry;
			}
		}
	}
}
