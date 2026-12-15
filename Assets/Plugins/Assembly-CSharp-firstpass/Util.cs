using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using KSerialization;
using UnityEngine;

public static class Util
{
	public enum IterationInstruction : byte
	{
		Continue = 0,
		Halt = 1
	}

	private static HashSet<char> defaultInvalidUserInputChars = new HashSet<char>(Path.GetInvalidPathChars());

	private static HashSet<char> additionalInvalidUserInputChars = new HashSet<char>(new char[10] { '<', '>', ':', '"', '/', '?', '*', '\\', '!', '.' });

	private static KRandom random = new KRandom();

	private static string defaultRootFolder = Application.persistentDataPath;

	private static string consoleLogPath = Application.consoleLogPath;

	private static string operatingSystem = null;

	public static Predicate<KPrefabID> IsNullOrDestroyedPredicate = (KPrefabID pref) => pref.IsNullOrDestroyed();

	[Conditional("UNITY_EDITOR")]
	public static void WarnIfCapturing<T>(Predicate<T> pred)
	{
		if (pred.Target != null || !pred.Method.IsStatic)
		{
			Debug.LogWarning("Non-static or capturing predicate used");
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void WarnIfCapturing<T>(Action<T> action)
	{
		if (action.Target != null || !action.Method.IsStatic)
		{
			Debug.LogWarning("Non-static or capturing predicate used");
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void WarnIfCapturing<T1, T2>(Action<T1, T2> action)
	{
		if (action.Target != null || !action.Method.IsStatic)
		{
			Debug.LogWarning("Non-static or capturing predicate used");
		}
	}

	[Conditional("UNITY_EDITOR")]
	public static void WarnIfCapturing<T, Y>(Func<T, Y, bool> pred)
	{
		if (pred.Target != null || !pred.Method.IsStatic)
		{
			Debug.LogWarning("Non-static or capturing predicate used");
		}
	}

	public static void RemoveAtSwap<T>(this List<T> list, int index)
	{
		list[index] = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
	}

	public static void RemoveAllSwap<T>(this List<T> list, Predicate<T> pred)
	{
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (pred(list[num]))
			{
				list.RemoveAtSwap(num);
			}
		}
	}

	public static void RemoveAllSwap<T, Y>(this List<T> list, Func<T, Y, bool> pred, Y context)
	{
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (pred(list[num], context))
			{
				list.RemoveAtSwap(num);
			}
		}
	}

	public static void Swap<T>(ref T a, ref T b)
	{
		T val = a;
		a = b;
		b = val;
	}

	public static IEnumerable Reverse(IList list)
	{
		int i = list.Count - 1;
		while (i >= 0)
		{
			yield return list[i];
			int num = i - 1;
			i = num;
		}
	}

	public static void Swap(IList list_or_array, in int index_a, in int index_b)
	{
		object value = list_or_array[index_a];
		list_or_array[index_a] = list_or_array[index_b];
		list_or_array[index_b] = value;
	}

	public static float Remap(this float value, (float min, float max) fromRange, (float min, float max) toRange)
	{
		return (value - fromRange.min) / (fromRange.max - fromRange.min) * (toRange.max - toRange.min) + toRange.min;
	}

	public static void InitializeComponent(Component cmp)
	{
		if (cmp != null)
		{
			KMonoBehaviour kMonoBehaviour = cmp as KMonoBehaviour;
			if (kMonoBehaviour != null)
			{
				kMonoBehaviour.InitializeComponent();
			}
		}
	}

	public static void SpawnComponent(Component cmp)
	{
		if (cmp != null)
		{
			KMonoBehaviour kMonoBehaviour = cmp as KMonoBehaviour;
			if (kMonoBehaviour != null)
			{
				kMonoBehaviour.Spawn();
			}
		}
	}

	public static Component FindComponent(this Component cmp, string targetName)
	{
		return cmp.gameObject.FindComponent(targetName);
	}

	public static Component FindComponent(this GameObject go, string targetName)
	{
		Component component = go.GetComponent(targetName);
		InitializeComponent(component);
		return component;
	}

	public static T FindComponent<T>(this Component c) where T : Component
	{
		return c.gameObject.FindComponent<T>();
	}

	public static T FindComponent<T>(this GameObject go) where T : Component
	{
		T component = go.GetComponent<T>();
		InitializeComponent(component);
		return component;
	}

	public static T FindOrAddUnityComponent<T>(this Component cmp) where T : Component
	{
		return cmp.gameObject.FindOrAddUnityComponent<T>();
	}

	public static T FindOrAddUnityComponent<T>(this GameObject go) where T : Component
	{
		T val = go.GetComponent<T>();
		if (val == null)
		{
			val = go.AddComponent<T>();
		}
		return val;
	}

	public static Component RequireComponent(this Component cmp, string name)
	{
		return cmp.gameObject.RequireComponent(name);
	}

	public static Component RequireComponent(this GameObject go, string name)
	{
		Component component = go.GetComponent(name);
		if (component == null)
		{
			Debug.LogErrorFormat(go, "{0} '{1}' requires a component of type {2}!", go.GetType().ToString(), go.name, name);
			return null;
		}
		InitializeComponent(component);
		return component;
	}

	public static T RequireComponent<T>(this Component cmp) where T : Component
	{
		T component = cmp.gameObject.GetComponent<T>();
		if (component == null)
		{
			Debug.LogErrorFormat(cmp.gameObject, "{0} '{1}' requires a component of type {2} as requested by {3}!", cmp.gameObject.GetType().ToString(), cmp.gameObject.name, typeof(T).ToString(), cmp.GetType().ToString());
			return null;
		}
		InitializeComponent(component);
		return component;
	}

	public static T RequireComponent<T>(this GameObject gameObject) where T : Component
	{
		T component = gameObject.GetComponent<T>();
		if (component == null)
		{
			Debug.LogErrorFormat(gameObject, "{0} '{1}' requires a component of type {2}!", gameObject.GetType().ToString(), gameObject.name, typeof(T).ToString());
			return null;
		}
		InitializeComponent(component);
		return component;
	}

	public static void SetLayerRecursively(this GameObject go, int layer)
	{
		SetLayer(go.transform, layer);
	}

	public static void SetLayer(Transform t, int layer)
	{
		t.gameObject.layer = layer;
		for (int i = 0; i < t.childCount; i++)
		{
			SetLayer(t.GetChild(i), layer);
		}
	}

	public static void KDestroyGameObject(Component original)
	{
		Debug.Assert(original != null, "Attempted to destroy a GameObject that is already destroyed.");
		KDestroyGameObject(original.gameObject);
	}

	public static void KDestroyGameObject(GameObject original)
	{
		Debug.Assert(original != null, "Attempted to destroy a GameObject that is already destroyed.");
		original.DeleteObject();
	}

	public static T FindOrAddComponent<T>(this Component cmp) where T : Component
	{
		return cmp.gameObject.FindOrAddComponent<T>();
	}

	public static T FindOrAddComponent<T>(this GameObject go) where T : Component
	{
		T val = go.GetComponent<T>();
		if (val == null)
		{
			val = go.AddComponent<T>();
			KMonoBehaviour kMonoBehaviour = val as KMonoBehaviour;
			if (kMonoBehaviour != null && !KMonoBehaviour.isPoolPreInit && !kMonoBehaviour.IsInitialized())
			{
				Debug.LogErrorFormat("Could not find component " + typeof(T).ToString() + " on object " + go.ToString());
			}
		}
		else
		{
			InitializeComponent(val);
		}
		return val;
	}

	public static void PreInit(this GameObject go)
	{
		KMonoBehaviour.isPoolPreInit = true;
		KMonoBehaviour[] components = go.GetComponents<KMonoBehaviour>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].InitializeComponent();
		}
		KMonoBehaviour.isPoolPreInit = false;
	}

	public static T KInstantiate<T>(GameObject original, GameObject parent = null, string name = null) where T : class
	{
		GameObject gameObject = KInstantiate(original, parent);
		if (!(gameObject == null))
		{
			return gameObject.GetComponent<T>();
		}
		return null;
	}

	public static GameObject KInstantiate(GameObject original, Vector3 position)
	{
		return KInstantiate(original, position, Quaternion.identity);
	}

	public static GameObject KInstantiate(Component original, GameObject parent = null, string name = null)
	{
		return KInstantiate(original.gameObject, Vector3.zero, Quaternion.identity, parent, name);
	}

	public static GameObject KInstantiate(GameObject original, GameObject parent = null, string name = null)
	{
		return KInstantiate(original, Vector3.zero, Quaternion.identity, parent, name);
	}

	public static GameObject KInstantiate(GameObject original, Vector3 position, Quaternion rotation, GameObject parent = null, string name = null, bool initialize_id = true, int gameLayer = 0)
	{
		if (App.IsExiting)
		{
			return null;
		}
		GameObject gameObject = null;
		if (original == null)
		{
			DebugUtil.LogWarningArgs("Missing prefab");
		}
		if (gameObject == null)
		{
			if (original.GetComponent<RectTransform>() != null && parent != null)
			{
				gameObject = UnityEngine.Object.Instantiate(original, position, rotation);
				gameObject.transform.SetParent(parent.transform, worldPositionStays: true);
			}
			else
			{
				Transform parent2 = null;
				if (parent != null)
				{
					parent2 = parent.transform;
				}
				gameObject = UnityEngine.Object.Instantiate(original, position, rotation, parent2);
			}
			if (gameLayer != 0)
			{
				gameObject.SetLayerRecursively(gameLayer);
			}
		}
		if (name != null)
		{
			gameObject.name = name;
		}
		else
		{
			gameObject.name = original.name;
		}
		KPrefabID component = gameObject.GetComponent<KPrefabID>();
		if (component != null)
		{
			if (initialize_id)
			{
				component.InstanceID = KPrefabID.GetUniqueID();
				KPrefabIDTracker.Get().Register(component);
			}
			component.InitializeTags(force_initialize: true);
			KPrefabID component2 = original.GetComponent<KPrefabID>();
			component.CopyTags(component2);
			component.CopyInitFunctions(component2);
			component.RunInstantiateFn();
		}
		return gameObject;
	}

	public static T KInstantiateUI<T>(GameObject original, GameObject parent = null, bool force_active = false) where T : Component
	{
		return KInstantiateUI(original, parent, force_active).GetComponent<T>();
	}

	public static GameObject KInstantiateUI(GameObject original, GameObject parent = null, bool force_active = false)
	{
		if (App.IsExiting)
		{
			return null;
		}
		GameObject gameObject = null;
		if (original == null)
		{
			DebugUtil.LogWarningArgs("Missing prefab");
		}
		if (gameObject == null)
		{
			gameObject = UnityEngine.Object.Instantiate(original, (parent != null) ? parent.transform : null, worldPositionStays: false);
		}
		gameObject.name = original.name;
		if (force_active)
		{
			gameObject.SetActive(value: true);
		}
		return gameObject;
	}

	public static GameObject NewGameObject(GameObject parent, string name)
	{
		GameObject gameObject = new GameObject();
		if (parent != null)
		{
			gameObject.transform.parent = parent.transform;
		}
		if (name != null)
		{
			gameObject.name = name;
		}
		return gameObject;
	}

	public static T UpdateComponentRequirement<T>(this GameObject go, bool required = true) where T : Component
	{
		T val = go.GetComponent(typeof(T)) as T;
		if (!required && val != null)
		{
			UnityEngine.Object.DestroyImmediate(val, allowDestroyingAssets: true);
			val = null;
		}
		else if (required && val == null)
		{
			val = go.AddComponent(typeof(T)) as T;
		}
		return val;
	}

	public static string FormatTwoDecimalPlace(float value)
	{
		return $"{value:0.00}";
	}

	public static string FormatOneDecimalPlace(float value)
	{
		return $"{value:0.0}";
	}

	public static string FormatWholeNumber(float value)
	{
		return $"{value:0}";
	}

	public static bool IsInputCharacterValid(char _char, bool isPath = false, bool allowNewLine = false)
	{
		if ((!isPath & allowNewLine) && _char == '\n')
		{
			return true;
		}
		if (defaultInvalidUserInputChars.Contains(_char))
		{
			return false;
		}
		if (!isPath && additionalInvalidUserInputChars.Contains(_char))
		{
			return false;
		}
		return true;
	}

	public static bool IsInputStringValid(string input, bool isPath = false, bool allowNewLine = false)
	{
		for (int i = 0; i < input.Length; i++)
		{
			if (!IsInputCharacterValid(input[i], isPath, allowNewLine))
			{
				return false;
			}
		}
		return true;
	}

	public static void ScrubInputField(KInputTextField inputField, bool isPath = false, bool allowNewLine = false)
	{
		for (int num = inputField.text.Length - 1; num >= 0; num--)
		{
			if (num < inputField.text.Length && !IsInputCharacterValid(inputField.text[num], isPath, allowNewLine))
			{
				inputField.text = inputField.text.Remove(num, 1);
			}
		}
	}

	public static string StripTextFormatting(string original)
	{
		return Regex.Replace(original, "<[^>]*>([^<]*)<[^>]*>", "$1");
	}

	public static void Reset(Transform transform)
	{
		transform.SetLocalPosition(Vector3.zero);
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
	}

	public static float GaussianRandom(float mu = 0f, float sigma = 1f)
	{
		double num = random.NextDouble();
		double num2 = random.NextDouble();
		double num3 = Mathf.Sqrt(-2f * Mathf.Log((float)num)) * Mathf.Sin(MathF.PI * 2f * (float)num2);
		return (float)((double)mu + (double)sigma * num3);
	}

	public static void Shuffle<T>(this IList<T> list)
	{
		list.ShuffleSeeded(random);
	}

	public static Bounds GetBounds(GameObject go)
	{
		Bounds bounds = default;
		bool first = true;
		GetBounds(go, ref bounds, ref first);
		return bounds;
	}

	private static void GetBounds(GameObject go, ref Bounds bounds, ref bool first)
	{
		if (!(go != null))
		{
			return;
		}
		MeshRenderer component = go.GetComponent<MeshRenderer>();
		if (component != null)
		{
			if (first)
			{
				bounds = component.bounds;
				first = false;
			}
			else
			{
				bounds.Encapsulate(component.bounds);
			}
		}
		for (int i = 0; i < go.transform.childCount; i++)
		{
			GetBounds(go.transform.GetChild(i).gameObject, ref bounds, ref first);
		}
	}

	public static bool IsOnLeftSideOfScreen(Vector3 position)
	{
		return position.x < (float)Screen.width;
	}

	public static void Write(this BinaryWriter writer, Vector2 v)
	{
		writer.WriteSingleFast(v.x);
		writer.WriteSingleFast(v.y);
	}

	public static void Write(this BinaryWriter writer, Vector3 v)
	{
		writer.WriteSingleFast(v.x);
		writer.WriteSingleFast(v.y);
		writer.WriteSingleFast(v.z);
	}

	public static Vector2 ReadVector2(this BinaryReader reader)
	{
		return new Vector2
		{
			x = reader.ReadSingle(),
			y = reader.ReadSingle()
		};
	}

	public static Vector3 ReadVector3(this BinaryReader reader)
	{
		return new Vector3
		{
			x = reader.ReadSingle(),
			y = reader.ReadSingle(),
			z = reader.ReadSingle()
		};
	}

	public static void Write(this BinaryWriter writer, Quaternion q)
	{
		writer.WriteSingleFast(q.x);
		writer.WriteSingleFast(q.y);
		writer.WriteSingleFast(q.z);
		writer.WriteSingleFast(q.w);
	}

	public static Quaternion ReadQuaternion(this BinaryReader reader)
	{
		return new Quaternion
		{
			x = reader.ReadSingle(),
			y = reader.ReadSingle(),
			z = reader.ReadSingle(),
			w = reader.ReadSingle()
		};
	}

	public static Color ColorFromHex(string hex)
	{
		int num = Convert.ToInt32(hex, 16);
		float r = 1f;
		float g = 1f;
		float b = 1f;
		float a = 1f;
		if (hex.Length == 6)
		{
			r = (num >> 16) & 0xFF;
			r /= 255f;
			g = (num >> 8) & 0xFF;
			g /= 255f;
			b = num & 0xFF;
			b /= 255f;
		}
		else if (hex.Length == 8)
		{
			r = (num >> 24) & 0xFF;
			r /= 255f;
			g = (num >> 16) & 0xFF;
			g /= 255f;
			b = (num >> 8) & 0xFF;
			b /= 255f;
			a = num & 0xFF;
			a /= 255f;
		}
		return new Color(r, g, b, a);
	}

	public static string ToHexString(this Color c)
	{
		return $"{(int)(c.r * 255f):X2}{(int)(c.g * 255f):X2}{(int)(c.b * 255f):X2}{(int)(c.a * 255f):X2}";
	}

	public static string ToHexString(this Color32 c)
	{
		return $"{(int)c.r:X2}{(int)c.g:X2}{(int)c.b:X2}{(int)c.a:X2}";
	}

	public static void Signal(this System.Action action)
	{
		action?.Invoke();
	}

	public static void Signal<T>(this Action<T> action, T parameter)
	{
		action?.Invoke(parameter);
	}

	public static RectTransform rectTransform(this GameObject go)
	{
		return go.GetComponent<RectTransform>();
	}

	public static RectTransform rectTransform(this Component cmp)
	{
		return cmp.GetComponent<RectTransform>();
	}

	public static T FindFirst<T>(this T[] array, Func<T, bool> condition) where T : class
	{
		if (condition == null)
		{
			if (array != null && array.Length != 0)
			{
				return array[0];
			}
			return null;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && condition(array[i]))
			{
				return array[i];
			}
		}
		return null;
	}

	public static T[] Append<T>(this T[] array, T item)
	{
		T[] array2 = new T[array.Length + 1];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i];
		}
		array2[array.Length] = item;
		return array2;
	}

	public static T[] Append<T>(this T[] array, T[] items)
	{
		T[] array2 = new T[array.Length + items.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i];
		}
		for (int j = 0; j < items.Length; j++)
		{
			array2[array.Length + j] = items[j];
		}
		return array2;
	}

	public static T[] Append<T>(this T[] array, List<T> items)
	{
		if (items == null)
		{
			return array;
		}
		T[] array2 = new T[array.Length + items.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = array[i];
		}
		for (int j = 0; j < items.Count; j++)
		{
			array2[array.Length + j] = items[j];
		}
		return array2;
	}

	public static T[] Concat<T>(this T[] a1, T[] a2)
	{
		T[] array = new T[a1.Length + a2.Length];
		a1.CopyTo(array, 0);
		a2.CopyTo(array, a1.Length);
		return array;
	}

	public static string GetOperatingSystem()
	{
		if (operatingSystem != null)
		{
			return operatingSystem;
		}
		operatingSystem = SystemInfo.operatingSystem;
		return operatingSystem;
	}

	public static string GetKleiRootPath()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Klei");
		}
		return defaultRootFolder;
	}

	public static string GetTitleFolderName()
	{
		return "OxygenNotIncluded";
	}

	public static string GetRetiredColoniesFolderName()
	{
		return "RetiredColonies";
	}

	public static string GetKleiItemUserDataFolderName()
	{
		return "KleiItemData";
	}

	public static string RootFolder()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor)
		{
			return Path.Combine(GetKleiRootPath(), GetTitleFolderName());
		}
		return GetKleiRootPath();
	}

	public static string LogFilePath()
	{
		return consoleLogPath;
	}

	public static string LogsFolder()
	{
		return Path.GetDirectoryName(consoleLogPath);
	}

	public static string CacheFolder()
	{
		return Path.Combine(defaultRootFolder, "cache");
	}

	public static Transform FindTransformRecursive(Transform node, string name)
	{
		if (node.name == name)
		{
			return node;
		}
		for (int i = 0; i < node.childCount; i++)
		{
			Transform transform = FindTransformRecursive(node.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static Vector3 ReadVector3(this IReader reader)
	{
		return new Vector3
		{
			x = reader.ReadSingle(),
			y = reader.ReadSingle(),
			z = reader.ReadSingle()
		};
	}

	public static Quaternion ReadQuaternion(this IReader reader)
	{
		return new Quaternion
		{
			x = reader.ReadSingle(),
			y = reader.ReadSingle(),
			z = reader.ReadSingle(),
			w = reader.ReadSingle()
		};
	}

	public static T GetRandom<T>(this T[] tArray)
	{
		return tArray[UnityEngine.Random.Range(0, tArray.Length)];
	}

	public static T GetRandom<T>(this List<T> tList)
	{
		return tList[UnityEngine.Random.Range(0, tList.Count)];
	}

	public static T GetRandom<T>(this IEnumerable<T> tEnumerable)
	{
		return tEnumerable.Shuffle().First();
	}

	public static void ShuffleList(IList list_or_array, System.Random random)
	{
		for (int index_a = list_or_array.Count - 1; index_a > 0; index_a--)
		{
			Swap(list_or_array, in index_a, random.Next(index_a + 1));
		}
	}

	public static void ShiftLeft<T>(this T[] array, T new_ending_value = default(T))
	{
		Array.Copy(array, 1, array, 0, array.Length - 1);
		array[^1] = new_ending_value;
	}

	public static void ShiftRight<T>(this T[] array, T new_starting_value = default(T))
	{
		Array.Copy(array, 0, array, 1, array.Length - 1);
		array[0] = new_starting_value;
	}

	public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> enumerable, System.Random random)
	{
		List<T> list = enumerable.ToList();
		ShuffleList(list, random);
		return list;
	}

	public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> enumerable)
	{
		return enumerable.Shuffle(new System.Random());
	}

	public static IOrderedEnumerable<T> StableSort<T>(this IEnumerable<T> enumerable)
	{
		return enumerable.OrderBy((T t) => t);
	}

	public static IOrderedEnumerable<T> StableSort<T>(this IEnumerable<T> enumerable, Comparer<T> comparer)
	{
		return enumerable.OrderBy((T t) => t, comparer);
	}

	public static IOrderedEnumerable<T> StableSort<T>(this IEnumerable<T> enumerable, Comparison<T> comparer)
	{
		return enumerable.OrderBy((T t) => t, Comparer<T>.Create(comparer));
	}

	public static IOrderedEnumerable<T> StableSort<T, TKey>(this IEnumerable<T> enumerable, Func<T, TKey> key_selector)
	{
		return enumerable.OrderBy(key_selector);
	}

	public static IOrderedEnumerable<T> StableSort<T, TKey>(this IEnumerable<T> enumerable, Func<T, TKey> key_selector, Comparer<TKey> comparer)
	{
		return enumerable.OrderBy(key_selector, comparer);
	}

	public static IOrderedEnumerable<T> StableSort<T, TKey>(this IEnumerable<T> enumerable, Func<T, TKey> key_selector, Comparison<TKey> comparer)
	{
		return enumerable.OrderBy(key_selector, Comparer<TKey>.Create(comparer));
	}

	public static float RandomVariance(float center, float plusminus)
	{
		return center + UnityEngine.Random.Range(0f - plusminus, plusminus);
	}

	public static bool IsNullOrWhiteSpace(this string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			return str == " ";
		}
		return true;
	}

	public static void ApplyInvariantCultureToThread(Thread thread)
	{
		if (Application.platform != RuntimePlatform.WindowsEditor)
		{
			thread.CurrentCulture = CultureInfo.InvariantCulture;
		}
	}

	public static bool IsNullOrDestroyed(this object obj)
	{
		if (obj == null)
		{
			return true;
		}
		if (obj is UnityEngine.Object obj2)
		{
			return obj2 == null;
		}
		return false;
	}

	public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> self, out TKey key, out TValue value)
	{
		key = self.Key;
		value = self.Value;
	}

	public static void Deconstruct<T, U>(this Pair<T, U> self, out T first, out U second)
	{
		first = self.first;
		second = self.second;
	}

	public static int IntPow(int x, int pow)
	{
		int num = 1;
		while (pow != 0)
		{
			if ((pow & 1) == 1)
			{
				num *= x;
			}
			x *= x;
			pow >>= 1;
		}
		return num;
	}

	public static string DebugToCommaSeparatedList(this string[] list)
	{
		if (list == null || list.Length == 0)
		{
			return string.Empty;
		}
		return string.Join(", ", list);
	}
}
