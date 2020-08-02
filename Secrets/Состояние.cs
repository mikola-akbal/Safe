using System;
using System.Collections.Generic;
using System.Drawing;

namespace Секреты
{
	/// <summary>
	/// Состояние
	/// </summary>
	public static class Состояние
	{
		/// <summary>
		/// Неизменённые Данные - те, что храняцца в файле
		/// </summary>
		public static Данные Неизменённые_Данные { get; set; }

		/// <summary>
		/// Изменяемые Данные
		/// </summary>
		public static Данные Изменяемые_Данные { get; set; }




		public static bool Есть_Ли_Изменения()
		{

		}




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
			var Новая_Запись = new Запись();

			Новая_Запись.Id = Guid.NewGuid();

			Новая_Запись.Имя = "Новая запись";

			Изменяемые_Данные.Записи.Add(Новая_Запись);
			Modified = true;
			UpdateListBox();
			Select(Новая_Запись);
		}

		public static void Удалить_Запись(Запись Запись)
		{
			Data.Записи.Remove(Запись);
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

			var ЗаписиListBox = Главная_Форма.Instance.ЗаписиListBox;
			var Поле_Фильтра = Главная_Форма.Instance.Поле_Фильтра;

			ЗаписиListBox.BeginUpdate();

			var SelectedЗапись = ЗаписиListBox.SelectedItem as Запись;

			/* Удалять напрямую из ЗаписиListBox.Items не могу,
			 * поскольку нарушаецца итератор
			 * 
			 * Формируем список элементов, которые нужно удалить
			*/
			var RemoveList = new List<Запись>();

			foreach (Запись Запись in ЗаписиListBox.Items)
			{
				bool Remove = false;

				/* Если список не содержит такого элемента - элемент был удалён,
				 * то удаляем его из ListBox-а
				*/
				if (!Data.Записи.Contains(Запись))
				{
					Remove = true;
				}
				// Если имя элемента отбрасываецца фильтром
				else if (!Запись.Имя.ToLower().Contains(Поле_Фильтра.Text.ToLower()))
				{
					// И этот элемент не являецца выбранным,
					if (Запись != SelectedЗапись)
					{
						// Тоже удаляем его из ListBox-а
						Remove = true;
					}
				}

				if (Remove)
				{
					if (!RemoveList.Contains(Запись))
					{
						RemoveList.Add(Запись);
					}
				}
			}

			// Теперь удаляем эти элементы из списка
			foreach (var Запись in RemoveList)
			{
				ЗаписиListBox.Items.Remove(Запись);
			}

			/* Теперь добавляем элементы, которые появились
			 * 
			 * Проходим по списку
			*/
			foreach (var Запись in Data.Записи)
			{
				// Если имя соотвецтвует фильтру
				if (Запись.Name.Contains(Поле_Фильтра.Text))
				{
					// Если такого элемента ещё нет в ListBox-е
					if (!ЗаписиListBox.Items.Contains(Запись))
					{
						ЗаписиListBox.Items.Add(Запись);
					}
				}
			}

			if (Modified)
			{
				ЗаписиListBox.BackColor = Color.LightPink;
			}
			else
			{
				ЗаписиListBox.BackColor = Color.LightGreen;
			}

			ЗаписиListBox.EndUpdate();
		}

		public static void Select(Запись Запись)
		{
			// Если Главная_Форма ещё не создана
			if (Главная_Форма.Instance == null)
			{
				return;
			}

			var ЗаписиListBox = Главная_Форма.Instance.ЗаписиListBox;

			ЗаписиListBox.SelectedItem = Запись;
		}

		/// <summary>
		/// Обновить Метка_Последнего_Сохранения
		/// </summary>
		public static void UpdateПоследнее_Сохранение()
		{
			// Если Главная_Форма ещё не создана
			if (Главная_Форма.Instance == null)
			{
				return;
			}

			var Метка_Последнего_Сохранения = Главная_Форма.Instance.Метка_Последнего_Сохранения;

			if (Data.Последнее_Сохранение != null)
			{
				Метка_Последнего_Сохранения.Text = "Послед. сохр.: " + ((DateTime)Data.Последнее_Сохранение).ToString("yyyy.MM.dd HH:mm:ss");
			}
			else
			{
				Метка_Последнего_Сохранения.Text = null;
			}
		}
	}
}
