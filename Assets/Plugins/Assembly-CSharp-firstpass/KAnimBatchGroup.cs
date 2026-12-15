using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class KAnimBatchGroup
{
	public class KAnimBatchTextureCache
	{
		public class Entry
		{
			public int texturePropertyId;

			public int textureSizePropertyId;

			public int cacheIndex = -1;

			public Texture2D texture { get; private set; }

			public int width => texture.width;

			public int height => texture.height;

			public Vector2 texelSize => texture.texelSize;

			public string name
			{
				get
				{
					return texture.name;
				}
				set
				{
					texture.name = value;
				}
			}

			public Entry(int float4s_width, int float4s_height)
			{
				if (float4s_width <= 0 || !MathUtil.IsPowerOfTwo(float4s_width))
				{
					DebugUtil.DevAssert(test: false, $"Width ({float4s_width}) must be a power of two in order for fast indexing of the texture to work!");
				}
				texture = new Texture2D(float4s_width, float4s_height, TextureFormat.RGBAFloat, mipChain: false);
				texture.wrapMode = TextureWrapMode.Clamp;
				texture.filterMode = FilterMode.Point;
				texture.anisoLevel = 0;
			}

			public void SetTextureAndSize(MaterialPropertyBlock property_block)
			{
				if (width <= 0 || !MathUtil.IsPowerOfTwo(width))
				{
					DebugUtil.DevAssert(test: false, $"Width ({width}) must be a power of two in order for fast indexing of the texture to work!");
				}
				Vector2I vector2I = MathUtil.PowerOfTwoToMaskAndShift(width);
				property_block.SetTexture(texturePropertyId, texture);
				property_block.SetVector(textureSizePropertyId, new Vector4(texelSize.x, texelSize.y, vector2I.x, vector2I.y));
			}

			public NativeArray<byte> GetDataPointer()
			{
				return texture.GetRawTextureData<byte>();
			}

			public NativeArray<float> GetFloatDataPointer()
			{
				return texture.GetRawTextureData<float>();
			}

			public void Apply()
			{
				texture.Apply();
			}
		}

		private Dictionary<Vector2I, List<Entry>> unused = new Dictionary<Vector2I, List<Entry>>();

		private Dictionary<Vector2I, List<Entry>> inuse = new Dictionary<Vector2I, List<Entry>>();

		public Entry Get(int float4s_width, int float4s_height, int texture_property_id, int texture_size_property_id)
		{
			Vector2I key = new Vector2I(float4s_width, float4s_height);
			List<Entry> value = null;
			if (!unused.TryGetValue(key, out value))
			{
				value = new List<Entry>();
				unused.Add(key, value);
			}
			Entry entry = null;
			if (value.Count > 0)
			{
				int index = value.Count - 1;
				entry = value[index];
				value.RemoveAt(index);
			}
			else
			{
				entry = new Entry(float4s_width, float4s_height);
			}
			entry.texturePropertyId = texture_property_id;
			entry.textureSizePropertyId = texture_size_property_id;
			List<Entry> value2 = null;
			if (!inuse.TryGetValue(key, out value2))
			{
				value2 = new List<Entry>();
				inuse.Add(key, value2);
			}
			value2.Add(entry);
			entry.cacheIndex = value2.Count - 1;
			return entry;
		}

		public void Free(Entry entry)
		{
			Vector2I key = new Vector2I(entry.texture.width, entry.texture.height);
			int cacheIndex = entry.cacheIndex;
			entry.cacheIndex = -1;
			List<Entry> value = null;
			if (inuse.TryGetValue(key, out value))
			{
				int num = value.Count - 1;
				if (num != cacheIndex)
				{
					Entry entry2 = value[num];
					entry2.cacheIndex = cacheIndex;
					value[cacheIndex] = entry2;
					value[num] = null;
					value.RemoveAt(num);
				}
			}
			List<Entry> value2 = null;
			if (unused.TryGetValue(key, out value2))
			{
				value2.Add(entry);
			}
		}

		public void Finalise()
		{
			foreach (KeyValuePair<Vector2I, List<Entry>> item in inuse)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					Object.Destroy(item.Value[i].texture);
				}
			}
			inuse.Clear();
			foreach (KeyValuePair<Vector2I, List<Entry>> item2 in unused)
			{
				for (int j = 0; j < item2.Value.Count; j++)
				{
					Object.Destroy(item2.Value[j].texture);
				}
			}
			unused.Clear();
		}
	}

	public enum RendererType
	{
		Default = 0,
		UI = 1,
		StaticBatch = 2,
		DontRender = 3,
		AnimOnly = 4,
		BuildAndAnims = 5
	}

	public enum MaterialType
	{
		Default = 0,
		Simple = 1,
		Placer = 2,
		UI = 3,
		Invisible = 4,
		Human = 5,
		Shine = 6,
		DefaultInsideVistas = 7,
		NumMaterials = 8
	}

	public static int ShaderProperty_SYMBOLS_PER_BUILD = Shader.PropertyToID("SYMBOLS_PER_BUILD");

	public static int ShaderProperty_ANIM_TEXTURE_START_OFFSET = Shader.PropertyToID("ANIM_TEXTURE_START_OFFSET");

	public static int ShaderProperty_SYMBOL_OVERRIDES_PER_BUILD = Shader.PropertyToID("SYMBOL_OVERRIDES_PER_BUILD");

	private static KAnimBatchTextureCache cache = new KAnimBatchTextureCache();

	public int batchCount;

	private Vector2I size = new Vector2I(0, 0);

	private static int ShaderProperty_BUILD_AND_ANIM_TEXTURE_SIZE = Shader.PropertyToID("BUILD_AND_ANIM_TEXTURE_SIZE");

	private static int ShaderProperty_buildAndAnimTex = Shader.PropertyToID("buildAndAnimTex");

	private static int ShaderProperty_INSTANCE_TEXTURE_SIZE = Shader.PropertyToID("INSTANCE_TEXTURE_SIZE");

	private static int ShaderProperty_instanceTex = Shader.PropertyToID("instanceTex");

	private Dictionary<KAnimConverter.PostProcessingEffects, Material> postEffectMaterials = new Dictionary<KAnimConverter.PostProcessingEffects, Material>();

	private Material[] materials;

	public int maxGroupSize { get; private set; }

	public Mesh mesh { get; private set; }

	public HashedString batchID { get; private set; }

	public KBatchGroupData data { get; private set; }

	public KAnimBatchTextureCache.Entry buildAndAnimTex { get; private set; }

	public bool InitOK => size.x > 0;

	public static void FinalizeTextureCache()
	{
		cache.Finalise();
	}

	public static string GetShaderNameForMaterialType(MaterialType material_type)
	{
		return material_type switch
		{
			MaterialType.Simple => "Klei/AnimationSimple", 
			MaterialType.UI => "Klei/BatchedAnimationUI", 
			MaterialType.Invisible => "Klei/AnimationInvisible", 
			MaterialType.Human => "Klei/BatchedAnimationHuman", 
			MaterialType.Shine => "Klei/BatchedAnimationShine", 
			_ => "Klei/BatchedAnimation", 
		};
	}

	private Material CreateMaterial(MaterialType material_type)
	{
		Material material = new Material(Shader.Find(GetShaderNameForMaterialType(material_type)));
		material.name = "Material:" + batchID.ToString();
		material.SetFloat(ShaderProperty_SYMBOLS_PER_BUILD, data.maxSymbolsPerBuild);
		material.SetFloat(ShaderProperty_ANIM_TEXTURE_START_OFFSET, data.animDataStartOffset / 4);
		material.SetFloat(ShaderProperty_SYMBOL_OVERRIDES_PER_BUILD, data.symbolFrameInstances.Count);
		if (material_type == MaterialType.DefaultInsideVistas)
		{
			material.SetInt("_StencilRef", 3);
			material.SetFloat("_StencilComp", 4f);
			material.SetFloat("_StencilPass", 0f);
		}
		return material;
	}

	private Material CreatePostProcesingMaterial(KAnimConverter.PostProcessingEffects effect)
	{
		Material material = new Material(Shader.Find(KAnimConverter.ShaderNameForPostProcessingEffect[effect]));
		material.name = "Material:" + batchID.ToString() + "_PST";
		material.SetFloat(ShaderProperty_SYMBOLS_PER_BUILD, data.maxSymbolsPerBuild);
		material.SetFloat(ShaderProperty_ANIM_TEXTURE_START_OFFSET, data.animDataStartOffset / 4);
		material.SetFloat(ShaderProperty_SYMBOL_OVERRIDES_PER_BUILD, data.symbolFrameInstances.Count);
		return material;
	}

	public Material GetPostProcessingMaterial(KAnimConverter.PostProcessingEffects effectToRender)
	{
		if (!postEffectMaterials.TryGetValue(effectToRender, out var value))
		{
			value = CreatePostProcesingMaterial(effectToRender);
			postEffectMaterials[effectToRender] = value;
		}
		return value;
	}

	public Material GetMaterial(MaterialType material_type)
	{
		if (materials[(int)material_type] == null)
		{
			materials[(int)material_type] = CreateMaterial(material_type);
		}
		return materials[(int)material_type];
	}

	public KAnimBatchGroup(HashedString id)
	{
		data = KAnimBatchManager.Instance().GetBatchGroupData(id);
		materials = new Material[8];
		batchID = id;
		KAnimGroupFile.Group obj = KAnimGroupFile.GetGroup(id);
		if (obj != null)
		{
			maxGroupSize = obj.maxGroupSize;
			if (maxGroupSize <= 0)
			{
				maxGroupSize = 30;
			}
			SetupMeshData();
			InitBuildAndAnimTex();
		}
	}

	public void FreeResources()
	{
		if (buildAndAnimTex != null)
		{
			cache.Free(buildAndAnimTex);
			buildAndAnimTex = null;
		}
		for (int i = 0; i < 8; i++)
		{
			if (materials[i] != null)
			{
				Object.Destroy(materials[i]);
				materials[i] = null;
			}
		}
		if (mesh != null)
		{
			Object.Destroy(mesh);
			mesh = null;
		}
		if (data != null)
		{
			data.FreeResources();
		}
		data = null;
	}

	public static Vector2I GetBestTextureSize(int cost)
	{
		int num = MathUtil.RoundToNextPowerOfTwo(Mathf.CeilToInt(Mathf.Sqrt(cost)));
		int num2 = (cost - 1) / num + 1;
		int num3 = 16;
		num2 = Mathf.CeilToInt((float)num2 / (float)num3) * num3;
		return new Vector2I(num, num2);
	}

	private void SetupMeshData()
	{
		Debug.Assert(maxGroupSize > 0, "Group size must be >0");
		maxGroupSize = Mathf.Min(maxGroupSize, 30);
		mesh = BuildMesh(maxGroupSize * data.maxVisibleSymbols);
		int cost = Mathf.CeilToInt((float)(maxGroupSize * 28) / 4f);
		size = GetBestTextureSize(cost);
	}

	private int GetBuildDataSize()
	{
		return Mathf.CeilToInt((float)(data.GetBuildSymbolFrameCount() * 12) / 4f);
	}

	private int GetAnimDataSize()
	{
		int num = 4;
		List<KAnim.Anim.Frame> animFrames = data.GetAnimFrames();
		if (animFrames.Count == 0)
		{
			num += data.symbolFrameInstances.Count * 4;
			num += data.symbolFrameInstances.Count * 8;
		}
		else
		{
			num += animFrames.Count * 4;
			List<KAnim.Anim.FrameElement> animFrameElements = data.GetAnimFrameElements();
			num += animFrameElements.Count * 8;
		}
		return Mathf.CeilToInt((float)num / 4f);
	}

	public void InitBuildAndAnimTex()
	{
		int num = GetBuildDataSize() + GetAnimDataSize();
		Vector2I bestTextureSize = GetBestTextureSize(num);
		buildAndAnimTex = cache.Get(bestTextureSize.x, bestTextureSize.y, ShaderProperty_buildAndAnimTex, ShaderProperty_BUILD_AND_ANIM_TEXTURE_SIZE);
		buildAndAnimTex.name = "BuildAndAnimData:" + batchID.ToString();
		if (num > buildAndAnimTex.width * buildAndAnimTex.height)
		{
			Debug.LogErrorFormat("Texture is the wrong size! {0} <= {1}", num, buildAndAnimTex.width * buildAndAnimTex.height);
		}
		NativeArray<float> floatDataPointer = buildAndAnimTex.GetFloatDataPointer();
		int start_index = data.WriteBuildData(floatDataPointer);
		data.WriteAnimData(start_index, floatDataPointer);
		buildAndAnimTex.texture.Apply(updateMipmaps: false, makeNoLongerReadable: true);
	}

	private Mesh BuildMesh(int numQuads)
	{
		Mesh mesh = new Mesh();
		int[] array = new int[numQuads * 6];
		for (int i = 0; i < numQuads; i++)
		{
			int num = i * 6;
			int num2 = (array[num] = i * 4);
			array[num + 1] = num2 + 1;
			array[num + 2] = num2 + 2;
			array[num + 3] = num2 + 1;
			array[num + 4] = num2 + 2;
			array[num + 5] = num2 + 3;
		}
		Vector3[] array2 = new Vector3[numQuads * 4];
		Vector3[] array3 = new Vector3[numQuads * 4];
		for (int j = 0; j < numQuads; j++)
		{
			int num3 = j * 4;
			array2[num3] = Vector3.zero;
			array2[num3 + 1] = Vector3.zero;
			array2[num3 + 2] = Vector3.zero;
			array2[num3 + 3] = Vector3.zero;
			int num4 = j / data.maxVisibleSymbols;
			int num5 = data.maxVisibleSymbols - j % data.maxVisibleSymbols - 1;
			array3[num3] = new Vector3(num4, num5, 0f);
			array3[num3 + 1] = new Vector3(num4, num5, 1f);
			array3[num3 + 2] = new Vector3(num4, num5, 2f);
			array3[num3 + 3] = new Vector3(num4, num5, 3f);
		}
		mesh.name = "BatchGroup:" + batchID.ToString();
		mesh.vertices = array2;
		mesh.SetUVs(0, array3);
		mesh.SetIndices(array, MeshTopology.Triangles, 0);
		mesh.bounds = new Bounds(Vector3.zero, new Vector3(float.MaxValue, float.MaxValue, float.MaxValue));
		return mesh;
	}

	public KAnimBatchTextureCache.Entry CreateTexture(string name, int width, int height, int texture_property_id, int texture_size_property_id)
	{
		DebugUtil.Assert(width > 0 && height > 0);
		KAnimBatchTextureCache.Entry entry = cache.Get(width, height, texture_property_id, texture_size_property_id);
		entry.name = name;
		return entry;
	}

	public KAnimBatchTextureCache.Entry CreateTexture()
	{
		if (size.x <= 0)
		{
			Debug.LogErrorFormat("Need to init AnimBatchGroup [{0}] first!", batchID);
		}
		return CreateTexture("InstanceData:" + batchID.ToString(), size.x, size.y, ShaderProperty_instanceTex, ShaderProperty_INSTANCE_TEXTURE_SIZE);
	}

	public void FreeTexture(KAnimBatchTextureCache.Entry entry)
	{
		cache.Free(entry);
	}

	public void GetDataTextures(MaterialPropertyBlock matProperties, KAnimBatch.AtlasList atlases)
	{
		if (buildAndAnimTex != null)
		{
			buildAndAnimTex.SetTextureAndSize(matProperties);
		}
		matProperties.SetFloat(ShaderProperty_ANIM_TEXTURE_START_OFFSET, data.animDataStartOffset / 4);
		for (int i = 0; i < data.textures.Count; i++)
		{
			atlases.Add(data.textures[i]);
		}
	}
}
