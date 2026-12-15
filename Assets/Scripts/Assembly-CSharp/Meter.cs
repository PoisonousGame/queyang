using UnityEngine;

[AddComponentMenu("KMonoBehaviour/scripts/Meter")]
public class Meter : KMonoBehaviour
{
	public enum Offset
	{
		Infront = 0,
		Behind = 1,
		UserSpecified = 2,
		NoChange = 3
	}
}
