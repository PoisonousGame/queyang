using System.Diagnostics;
using ObjectCloner;

namespace ProcGen
{
	[DebuggerDisplay("{layout.name}")]
	public class MutatedClusterLayout
	{
		public ClusterLayout layout;

		public MutatedClusterLayout(ClusterLayout layout)
		{
			this.layout = SerializingCloner.Copy(layout);
		}
	}
}
