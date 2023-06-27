using System.Windows.Forms;




namespace Сейф.Компоненты
{
	public
	class
	TreeView : System.Windows.Forms.TreeView
	{
		public
		TreeView() : base()
		{
			NodeMouseClick += new TreeNodeMouseClickEventHandler(TreeView_NodeMouseClick);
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
