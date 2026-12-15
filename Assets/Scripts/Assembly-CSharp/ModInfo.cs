using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

[Serializable]
public struct ModInfo
{
	public enum Source
	{
		Local = 0,
		Steam = 1,
		Rail = 2
	}

	public enum ModType
	{
		WorldGen = 0,
		Scenario = 1,
		Mod = 2
	}

	[JsonConverter(typeof(StringEnumConverter))]
	public Source source;

	[JsonConverter(typeof(StringEnumConverter))]
	public ModType type;

	public string assetID;

	public string assetPath;

	public bool enabled;

	public bool markedForDelete;

	public bool markedForUpdate;

	public string description;

	public ulong lastModifiedTime;
}
