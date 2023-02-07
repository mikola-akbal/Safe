using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Секреты
{
	/// <summary>
	/// Дерево массивов байтов
	/// </summary>
	/// 
	/// <remarks>
	/// Дерево, узлами которого являются такие же деревья, а листьями являются массивы байтов byte[].
	/// 
	/// Предназначено для эффективного формирования массива байтов при большой высоте дерева.
	/// 
	/// Массив байтов, который представляет это дерево,
	/// формируется последовательным расположением всех листьев дерева.
	/// </remarks>
	public partial class Дерево_Массивов_Байтов
	{
		/// <summary>
		/// Список узлов и листьев, составляющих дерево
		/// </summary>
		/// 
		/// <remarks>
		/// object - это или узел - Дерево_Массивов_Байтов, или лист - byte[]
		/// </remarks>
		private readonly List<object> Список;




		public Дерево_Массивов_Байтов()
		{
			Список = new List<object>();
		}




		/// <summary>
		/// 
		/// </summary>
		/// 
		/// <param name="Начальная_Ёмкость">Начальная ёмкость списка узлов и листьев</param>
		public Дерево_Массивов_Байтов(int Начальная_Ёмкость)
		{
			Список = new List<object>(capacity: Начальная_Ёмкость);
		}
	}
}
