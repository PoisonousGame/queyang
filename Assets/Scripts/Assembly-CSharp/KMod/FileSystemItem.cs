namespace KMod
{
	public struct FileSystemItem
	{
		public enum ItemType
		{
			Directory = 0,
			File = 1
		}

		public string name;

		public ItemType type;
	}
}
