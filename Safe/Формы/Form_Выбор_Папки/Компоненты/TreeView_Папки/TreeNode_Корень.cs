namespace
Safe.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			TreeView_Папки
			{
				private
				TreeNode_Корень
				TreeNode_Корень
				{
					get
					{
						return
						Найти_TreeNode_Корень();
					}
				}




				/// <summary>
				/// Создаёт TreeNode Корень
				/// </summary>
				/// 
				/// <remarks>
				/// Создать_TreeNode_Корень() вызывается не из конструктора TreeView_Папки,
				/// а из Form_Выбор_Папки_Load() по той причине,
				/// что Designer портит код формы - добавляет TreeNode_Корень в код формы,
				/// из-за чего каждый раз, при внесении изменений в эту форму, приходится
				/// удалять из файла Designer лишний код.
				/// </remarks>
				public
				void
				Создать_TreeNode_Корень()
				{
					var
					TreeNode_Корень =
					new TreeNode_Корень();




					TreeNode_Корень.Text = "Корень";

					Nodes.Add(TreeNode_Корень);
				}




				/// <summary>
				/// Находит в TreeView_Папки TreeNode Корень и возвращает его.
				/// Находит всегда. Если не находит - выбрасывает исключение.
				/// </summary>
				private
				TreeNode_Корень
				Найти_TreeNode_Корень()
				{
					if (Nodes.Count != 1)
					{
						throw
						new
						Exception($"Nodes.Count ({Nodes.Count}) != 1");
					}




					var
					Единственный_TreeNode =
					Nodes[0];




					if (!(Единственный_TreeNode is TreeNode_Корень))
					{
						throw
						new
						Exception($"Единственный_TreeNode не является TreeNode_Корень. Тип Единственный_TreeNode = {Единственный_TreeNode.GetType().FullName}.");
					}




					var
					TreeNode_Корень =
					Единственный_TreeNode as TreeNode_Корень;




					if (TreeNode_Корень.Id_Папки != Guid.Empty)
					{
						throw
						new
						Exception($"TreeNode_Корень.Id_Папки ({TreeNode_Корень.Id_Папки}) != Guid.Empty");
					}




					return
					TreeNode_Корень;
				}
			}
		}
	}
}
