namespace Safe.Компоненты
{
	public
	class
	TreeView : System.Windows.Forms.TreeView
	{
		public
		TreeView() : base()
		{
			NodeMouseClick += TreeView_NodeMouseClick;
		}




		private
		void
		TreeView_NodeMouseClick
		(
			object sender,
			TreeNodeMouseClickEventArgs TreeNodeMouseClickEventArgs
		)
		{
			if (SelectedNode != TreeNodeMouseClickEventArgs.Node)
			{
				SelectedNode = TreeNodeMouseClickEventArgs.Node;
			}
		}
	}
}
