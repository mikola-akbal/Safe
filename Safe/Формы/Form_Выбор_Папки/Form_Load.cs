namespace Safe.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		private
		void
		Form_Выбор_Папки_Load(object sender, EventArgs e)
		{
			/// <remarks>
			/// Создать_TreeNode_Корень() вызывается не из конструктора TreeView_Папки,
			/// а из Form_Выбор_Папки_Load() по той причине,
			/// что Designer портит код формы - добавляет TreeNode_Корень в код формы,
			/// из-за чего каждый раз, при внесении изменений в эту форму, приходится
			/// удалять из файла Designer лишний код.
			/// </remarks>

			TreeView_Папки.Создать_TreeNode_Корень();




			TreeView_Папки.Отобразить(Данные);
		}
	}
}
