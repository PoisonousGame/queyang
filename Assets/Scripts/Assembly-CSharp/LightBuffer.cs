using System;
using UnityEngine;

public class LightBuffer : MonoBehaviour
{
	public int maxLights = 30;

	private Mesh Mesh;

	private Camera Camera;

	public float largestLightRange = 16f;

	[NonSerialized]
	public Material Material;

	[NonSerialized]
	public Material CircleMaterial;

	[NonSerialized]
	public Material ConeMaterial;

	private int ColorRangeTag;

	private int LightPosTag;

	private int LightDirectionAngleTag;

	private int TintColorTag;

	private int Layer;

	public RenderTexture Texture;

	public Texture WorldLight;

	public static LightBuffer Instance;

	private const RenderTextureFormat RTFormat = RenderTextureFormat.ARGBHalf;

	private void Awake()
	{
		Instance = this;
		ColorRangeTag = Shader.PropertyToID("_ColorRange");
		LightPosTag = Shader.PropertyToID("_LightPos");
		LightDirectionAngleTag = Shader.PropertyToID("_LightDirectionAngle");
		TintColorTag = Shader.PropertyToID("_TintColor");
		Camera = GetComponent<Camera>();
		Layer = LayerMask.NameToLayer("Lights");
		Mesh = new Mesh();
		Mesh.name = "Light Mesh";
		Mesh.vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(-1f, 1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(1f, 1f, 0f)
		};
		Mesh.uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f)
		};
		Mesh.triangles = new int[6] { 0, 1, 2, 2, 1, 3 };
		Mesh.bounds = new Bounds(Vector3.zero, new Vector3(float.MaxValue, float.MaxValue, float.MaxValue));
		Texture = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGBHalf);
		Texture.name = "LightBuffer";
		Camera.targetTexture = Texture;
	}

	private void LateUpdate()
	{
		if (PropertyTextures.instance == null)
		{
			return;
		}
		if (Texture.width != Screen.width || Texture.height != Screen.height)
		{
			Texture.DestroyRenderTexture();
			Texture = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGBHalf);
			Texture.name = "LightBuffer";
			Camera.targetTexture = Texture;
		}
		Matrix4x4 matrix = default;
		WorldLight = PropertyTextures.instance.GetTexture(PropertyTextures.Property.WorldLight);
		Material.SetTexture("_PropertyWorldLight", WorldLight);
		CircleMaterial.SetTexture("_PropertyWorldLight", WorldLight);
		ConeMaterial.SetTexture("_PropertyWorldLight", WorldLight);
		GridArea visibleAreaExtended = GridVisibleArea.GetVisibleAreaExtended((int)largestLightRange + 4);
		DictionaryPool<int, int, LightBuffer>.PooledDictionary pooledDictionary = DictionaryPool<int, int, LightBuffer>.Allocate();
		foreach (Light2D item in Components.Light2Ds.Items)
		{
			if (item == null || !visibleAreaExtended.Contains(item.cachedCell))
			{
				continue;
			}
			Vector3 position = item.transform.GetPosition();
			int key = Grid.PosToCell(position);
			pooledDictionary.TryGetValue(key, out var value);
			if (value >= maxLights)
			{
				continue;
			}
			pooledDictionary[key] = value + 1;
			MaterialPropertyBlock materialPropertyBlock = item.materialPropertyBlock;
			materialPropertyBlock.SetVector(ColorRangeTag, new Vector4(item.Color.r * item.IntensityAnimation, item.Color.g * item.IntensityAnimation, item.Color.b * item.IntensityAnimation, item.Range));
			position.x += item.Offset.x;
			position.y += item.Offset.y;
			materialPropertyBlock.SetVector(LightPosTag, new Vector4(position.x, position.y, 0f, 0f));
			Vector2 normalized = item.Direction.normalized;
			materialPropertyBlock.SetVector(LightDirectionAngleTag, new Vector4(normalized.x, normalized.y, 0f, item.Angle));
			Graphics.DrawMesh(Mesh, Vector3.zero, Quaternion.identity, Material, Layer, Camera, 0, materialPropertyBlock, castShadows: false, receiveShadows: false);
			if (item.drawOverlay)
			{
				materialPropertyBlock.SetColor(TintColorTag, item.overlayColour);
				switch (item.shape)
				{
				case LightShape.Circle:
					matrix.SetTRS(position, Quaternion.identity, Vector3.one * item.Range);
					Graphics.DrawMesh(Mesh, matrix, CircleMaterial, Layer, Camera, 0, materialPropertyBlock);
					break;
				case LightShape.Cone:
					matrix.SetTRS(position - Vector3.up * (item.Range * 0.5f), Quaternion.identity, new Vector3(1f, 0.5f, 1f) * item.Range);
					Graphics.DrawMesh(Mesh, matrix, ConeMaterial, Layer, Camera, 0, materialPropertyBlock);
					break;
				}
			}
			largestLightRange = Mathf.Max(largestLightRange, item.Range);
		}
		pooledDictionary.Recycle();
	}

	private void OnDestroy()
	{
		Instance = null;
	}
}
