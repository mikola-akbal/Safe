using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		/// <summary>
		/// Отображает модальное окно выбора папки.
		/// Возвращает Id выбранной Папки.
		/// Возвращает Guid.Empty, если выбран корень.
		/// Возвращает null, если выбор отменён.
		/// </summary>
		public
		static
		Guid?
		Выбрать_Папку(Сущности.Данные Данные)
		{
			if (Данные == null)
			{
				throw
				new
				ArgumentNullException($"Данные == null");
			}




			var
			Form_Выбор_Папки =
			new Form_Выбор_Папки();




			Form_Выбор_Папки.Данные = Данные;




			var
			Результат =
			Form_Выбор_Папки.ShowDialog();




			if (Результат != DialogResult.OK)
			{
				return
				null;
			}




			var
			Выбранный_TreeNode =
			Form_Выбор_Папки.TreeView_Папки.SelectedNode;




			if (Выбранный_TreeNode == null)
			{
				throw
				new
				Exception($"Выбранный_TreeNode == null - так быть не должно");
			}

			if (!(Выбранный_TreeNode is Form_Выбор_Папки.Компоненты.TreeView_Папки.TreeNode_Папка))
			{
				throw
				new
				Exception($"Выбранный_TreeNode не является TreeNode_Папка - так быть не должно");
			}




			var
			Выбранный_TreeNode_Папки =
			Выбранный_TreeNode as Form_Выбор_Папки.Компоненты.TreeView_Папки.TreeNode_Папка;




			return
			Выбранный_TreeNode_Папки.Id_Папки;
		}
	}
}
