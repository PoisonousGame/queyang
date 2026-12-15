public static class BoxedBools
{
	public static readonly Boxed<bool> True = new Boxed<bool>
	{
		value = true
	};

	public static readonly Boxed<bool> False = new Boxed<bool>
	{
		value = false
	};

	public static Boxed<bool> Box(bool b)
	{
		if (!b)
		{
			return False;
		}
		return True;
	}
}
