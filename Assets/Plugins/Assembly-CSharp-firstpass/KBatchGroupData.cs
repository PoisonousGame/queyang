using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class KBatchGroupData
{
	public const int SIZE_OF_SYMBOL_FRAME_ELEMENT = 12;

	public const int SIZE_OF_ANIM_FRAME = 4;

	public const int SIZE_OF_ANIM_FRAME_ELEMENT = 8;

	private const int MAX_VISIBLE_SYMBOLS = 120;

	public const int MAX_GROUP_SIZE = 30;

	private const int NULL_DATA_FRAME_ID = -1010;

	public HashedString groupID { get; private set; }

	public bool isSwap { get; private set; }

	public int maxVisibleSymbols { get; private set; }

	public int maxSymbolsPerBuild => frameElementSymbols.Count;

	public int maxSymbolFrameInstancesPerbuild => symbolFrameInstances.Count;

	public int animDataStartOffset => symbolFrameInstances.Count * 12;

	public List<KAnim.Anim> anims { get; private set; }

	public Dictionary<KAnimHashedString, int> animIndex { get; private set; }

	public List<KAnim.Anim.Frame> animFrames { get; private set; }

	public List<KAnim.Anim.FrameElement> frameElements { get; private set; }

	public List<KAnim.Build> builds { get; private set; }

	public List<KAnim.Build.Symbol> frameElementSymbols { get; private set; }

	public Dictionary<KAnimHashedString, int> frameElementSymbolIndices { get; private set; }

	public List<KAnim.Build.SymbolFrameInstance> symbolFrameInstances { get; private set; }

	public Dictionary<KAnimHashedString, int> textureStartIndex { get; private set; }

	public List<Texture2D> textures { get; private set; }

	public KBatchGroupData(HashedString id)
	{
		groupID = id;
		maxVisibleSymbols = 1;
		Init();
	}

	private void Init()
	{
		anims = new List<KAnim.Anim>();
		animIndex = new Dictionary<KAnimHashedString, int>();
		animFrames = new List<KAnim.Anim.Frame>();
		frameElements = new List<KAnim.Anim.FrameElement>();
		builds = new List<KAnim.Build>();
		frameElementSymbols = new List<KAnim.Build.Symbol>();
		frameElementSymbolIndices = new Dictionary<KAnimHashedString, int>();
		symbolFrameInstances = new List<KAnim.Build.SymbolFrameInstance>();
		textures = new List<Texture2D>();
		textureStartIndex = new Dictionary<KAnimHashedString, int>();
	}

	public void FreeResources()
	{
		if (anims != null)
		{
			anims.Clear();
			anims = null;
		}
		if (animIndex != null)
		{
			animIndex.Clear();
			animIndex = null;
		}
		if (animFrames != null)
		{
			animFrames.Clear();
			animFrames = null;
		}
		if (frameElements != null)
		{
			frameElements.Clear();
			frameElements = null;
		}
		if (builds != null)
		{
			builds.Clear();
			builds = null;
		}
		if (frameElementSymbols != null)
		{
			frameElementSymbols.Clear();
			frameElementSymbols = null;
		}
		if (symbolFrameInstances != null)
		{
			symbolFrameInstances.Clear();
			symbolFrameInstances = null;
		}
		if (textures != null)
		{
			textures.Clear();
			textures = null;
		}
		if (textureStartIndex != null)
		{
			textureStartIndex.Clear();
			textureStartIndex = null;
		}
	}

	public KAnim.Build AddNewBuildFile(KAnimHashedString fileHash)
	{
		textureStartIndex.Add(fileHash, textures.Count);
		KAnim.Build build = new KAnim.Build();
		build.textureStartIdx = textures.Count;
		build.fileHash = fileHash;
		build.index = builds.Count;
		builds.Add(build);
		return build;
	}

	public void AddTextures(List<Texture2D> buildtextures)
	{
		textures.AddRange(buildtextures);
	}

	public void AddAnim(KAnim.Anim anim)
	{
		Debug.Assert(anim.index == anims.Count);
		anims.Add(anim);
	}

	public KAnim.Anim GetAnim(int anim)
	{
		if (anim < 0 || anim >= anims.Count)
		{
			Debug.LogError($"Anim [{anim}] out of range [{anims.Count}] in batch [{groupID}]");
		}
		return anims[anim];
	}

	public KAnim.Build GetBuild(int index)
	{
		return builds[index];
	}

	public void UpdateMaxVisibleSymbols(int newCount)
	{
		maxVisibleSymbols = Mathf.Min(120, Mathf.Max(maxVisibleSymbols, newCount));
	}

	public KAnim.Build.Symbol GetSymbol(KAnimHashedString symbol_name)
	{
		int value = 0;
		if (!frameElementSymbolIndices.TryGetValue(symbol_name, out value))
		{
			return null;
		}
		return frameElementSymbols[value];
	}

	public KAnim.Build.Symbol GetSymbol(int index)
	{
		if (index >= 0 && index < frameElementSymbols.Count)
		{
			return frameElementSymbols[index];
		}
		return null;
	}

	public void AddBuildSymbol(KAnim.Build.Symbol symbol)
	{
		if (!frameElementSymbolIndices.ContainsKey(symbol.hash))
		{
			frameElementSymbolIndices.Add(symbol.hash, frameElementSymbols.Count);
		}
		frameElementSymbols.Add(symbol);
	}

	public int GetSymbolCount()
	{
		return frameElementSymbols.Count;
	}

	public KAnim.Build.SymbolFrameInstance GetSymbolFrameInstance(int index)
	{
		if (index >= 0 && index < symbolFrameInstances.Count)
		{
			return symbolFrameInstances[index];
		}
		return new KAnim.Build.SymbolFrameInstance
		{
			symbolIdx = -1
		};
	}

	public Texture2D GetTexure(int index)
	{
		if (index < 0 || textures == null || index >= textures.Count)
		{
			return null;
		}
		return textures[index];
	}

	public KAnim.Build.Symbol GetBuildSymbol(int idx)
	{
		if (frameElementSymbols == null || idx < 0 || idx >= frameElementSymbols.Count)
		{
			return null;
		}
		return frameElementSymbols[idx];
	}

	public bool TryGetFrame(int index, out KAnim.Anim.Frame frame)
	{
		if (index < 0 || index >= animFrames.Count)
		{
			frame = default;
			return false;
		}
		frame = animFrames[index];
		return true;
	}

	public KAnim.Anim.FrameElement GetFrameElement(int index)
	{
		return frameElements[index];
	}

	public List<KAnim.Anim.Frame> GetAnimFrames()
	{
		return animFrames;
	}

	public List<KAnim.Anim.FrameElement> GetAnimFrameElements()
	{
		return frameElements;
	}

	public int GetBuildSymbolFrameCount()
	{
		return symbolFrameInstances.Count;
	}

	public unsafe void WriteAnimData(int start_index, NativeArray<float> ptr)
	{
		float* unsafePtr = (float*)ptr.GetUnsafePtr();
		List<KAnim.Anim.Frame> list = GetAnimFrames();
		List<KAnim.Anim.FrameElement> animFrameElements = GetAnimFrameElements();
		int num = 1 + ((list.Count == 0) ? symbolFrameInstances.Count : list.Count);
		if (list.Count == 0 && symbolFrameInstances.Count == 0 && animFrameElements.Count == 0)
		{
			Debug.LogError("Eh, no data " + list.Count + " " + symbolFrameInstances.Count + " " + animFrameElements.Count);
		}
		unsafePtr[start_index++] = num;
		unsafePtr[start_index++] = list.Count;
		unsafePtr[start_index++] = animFrameElements.Count;
		unsafePtr[start_index++] = symbolFrameInstances.Count;
		if (list.Count == 0)
		{
			for (int i = 0; i < symbolFrameInstances.Count; i++)
			{
				WriteAnimFrame(unsafePtr, start_index, i, 1);
				start_index += 4;
			}
			for (int j = 0; j < symbolFrameInstances.Count; j++)
			{
				WriteAnimFrameElement(unsafePtr, start_index, j, Matrix2x3.identity, 1f);
				start_index += 8;
			}
			return;
		}
		for (int k = 0; k < list.Count; k++)
		{
			WriteAnimFrame(unsafePtr, start_index, list[k].firstElementIdx, list[k].numElements);
			start_index += 4;
		}
		for (int l = 0; l < animFrameElements.Count; l++)
		{
			KAnim.Anim.FrameElement frameElement = animFrameElements[l];
			if (frameElement.symbol == KGlobalAnimParser.MISSING_SYMBOL)
			{
				WriteAnimFrameElement(unsafePtr, start_index, -1, Matrix2x3.identity, 1f);
			}
			else
			{
				KAnim.Build.Symbol buildSymbol = GetBuildSymbol(GetSymbolIndex(frameElement.symbol));
				if (buildSymbol == null)
				{
					string[] obj = new string[5]
					{
						"Missing symbol for Anim Frame Element: [",
						HashCache.Get().Get(frameElement.symbol),
						": ",
						null,
						null
					};
					KAnimHashedString symbol = frameElement.symbol;
					obj[3] = symbol.ToString();
					obj[4] = "]";
					Debug.LogError(string.Concat(obj));
				}
				int frameIdx = buildSymbol.GetFrameIdx(frameElement.frame);
				WriteAnimFrameElement(unsafePtr, start_index, frameIdx, frameElement.transform, frameElement.multAlpha);
			}
			start_index += 8;
		}
	}

	public int GetFirstIndex(KAnimHashedString symbol)
	{
		return frameElementSymbols.FindIndex((KAnim.Build.Symbol fes) => fes.hash == symbol);
	}

	public int GetSymbolIndex(KAnimHashedString symbol)
	{
		int value = 0;
		if (!frameElementSymbolIndices.TryGetValue(symbol, out value))
		{
			return -1;
		}
		return value;
	}

	public int WriteBuildData(NativeArray<float> data)
	{
		for (int i = 0; i < symbolFrameInstances.Count; i++)
		{
			int num = i * 12;
			KAnim.Build.SymbolFrameInstance symbolFrameInstance = symbolFrameInstances[i];
			int buildImageIdx = symbolFrameInstance.buildImageIdx;
			data[num] = buildImageIdx;
			KAnim.Build.Symbol buildSymbol = GetBuildSymbol(symbolFrameInstance.symbolIdx);
			if (buildSymbol == null)
			{
				data[num + 1] = 0f;
				data[num + 2] = 0f;
			}
			else
			{
				data[num + 1] = buildSymbol.flags;
				data[num + 2] = buildSymbol.symbolIndexInSourceBuild;
			}
			data[num + 3] = 3.452817E+09f;
			data[num + 4] = symbolFrameInstance.bboxMin.x;
			data[num + 5] = symbolFrameInstance.bboxMin.y;
			data[num + 6] = symbolFrameInstance.bboxMax.x;
			data[num + 7] = symbolFrameInstance.bboxMax.y;
			data[num + 8] = symbolFrameInstance.uvMin.x;
			data[num + 9] = symbolFrameInstance.uvMin.y;
			data[num + 10] = symbolFrameInstance.uvMax.x;
			data[num + 11] = symbolFrameInstance.uvMax.y;
		}
		return symbolFrameInstances.Count * 12;
	}

	private unsafe void WriteAnimFrame(float* data, int startIndex, int firstElementIdx, int numElements)
	{
		data[startIndex] = firstElementIdx;
		data[startIndex + 1] = numElements;
	}

	private unsafe void WriteAnimFrameElement(float* data, int startIndex, int symbolFrameIdx, Matrix2x3 transform, float multAlpha)
	{
		if (symbolFrameIdx != -1010)
		{
			data[startIndex] = symbolFrameIdx;
			data[startIndex + 1] = multAlpha;
			data[startIndex + 2] = transform.m00;
			data[startIndex + 3] = transform.m01;
			data[startIndex + 4] = transform.m02;
			data[startIndex + 5] = transform.m10;
			data[startIndex + 6] = transform.m11;
			data[startIndex + 7] = transform.m12;
		}
		else
		{
			data[startIndex] = symbolFrameIdx;
			data[startIndex + 1] = multAlpha;
			data[startIndex + 2] = 0f;
			data[startIndex + 3] = 0f;
			data[startIndex + 4] = 0f;
			data[startIndex + 5] = 0f;
			data[startIndex + 6] = 0f;
			data[startIndex + 7] = 0f;
		}
	}
}
