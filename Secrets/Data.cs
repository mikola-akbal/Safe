using System;
using System.Collections.Generic;

namespace Secrets
{
	/// <summary>
	/// Данные
	/// </summary>
	public class Data
	{
		/// <summary>
		/// Время последнего сохранения
		/// </summary>
		public DateTime? LastSave { get; set; }

		/// <summary>
		/// Список записей
		/// </summary>
		public List<Entry> Entries { get; set; }
	}
}
