using System;
using System.Collections.Generic;
using System.Drawing;

namespace Secrets
{
	/// <summary>
	/// Состояние
	/// </summary>
	public static class Состояние
	{
		/// <summary>
		/// Флаг, показывающий, что в хранилище есть изменения - либо в элементах, либо изменился пароль.
		/// Т.е., чтобы внесённые изменения не потерялись, нужно выполнить сохранение в файл.
		/// </summary>
		public static bool Modified { get; set; }

		/// <summary>
		/// Новая запись
		/// </summary>
		public static void Новая_Запись()
		{
			var Новая_Запись = new Entry();

			Новая_Запись.Id = Guid.NewGuid().ToString();
			Новая_Запись.Name = "Nova";

			Data.Entries.Add(Новая_Запись);
			Modified = true;
			UpdateListBox();
			Select(Новая_Запись);
		}

		public static void Удалить_Запись(Entry Entry)
		{
			Data.Entries.Remove(Entry);
			Modified = true;
			UpdateListBox();
		}

		public static void UpdateListBox()
		{
			// Если Главная_Форма ещё не создана
			if (Главная_Форма.Instance == null)
			{
				return;
			}

			var EntriesListBox = Главная_Форма.Instance.EntriesListBox;
			var FilterTextBox = Главная_Форма.Instance.FilterTextBox;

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
				if (!Data.Entries.Contains(Entry))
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
			foreach (var Entry in Data.Entries)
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
			// Если Главная_Форма ещё не создана
			if (Главная_Форма.Instance == null)
			{
				return;
			}

			var EntriesListBox = Главная_Форма.Instance.EntriesListBox;

			EntriesListBox.SelectedItem = Entry;
		}

		/// <summary>
		/// Обновить LastSaveLabel
		/// </summary>
		public static void UpdateLastSave()
		{
			// Если Главная_Форма ещё не создана
			if (Главная_Форма.Instance == null)
			{
				return;
			}

			var LastSaveLabel = Главная_Форма.Instance.LastSaveLabel;

			if (Data.LastSave != null)
			{
				LastSaveLabel.Text = "Послед. сохр.: " + ((DateTime)Data.LastSave).ToString("yyyy.MM.dd HH:mm:ss");
			}
			else
			{
				LastSaveLabel.Text = null;
			}
		}
	}
}
