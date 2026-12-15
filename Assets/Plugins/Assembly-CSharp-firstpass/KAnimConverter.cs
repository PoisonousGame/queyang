using System;
using System.Collections.Generic;
using UnityEngine;

public class KAnimConverter
{
	[Flags]
	public enum PostProcessingEffects : byte
	{
		TemperatureOverlay = 1
	}

	public interface IAnimConverter
	{
		SymbolInstanceGpuData symbolInstanceGpuData { get; }

		SymbolOverrideInfoGpuData symbolOverrideInfoGpuData { get; }

		int GetMaxVisible();

		PostProcessingEffects GetPostProcessingEffectsCompatibility();

		float GetPostProcessingParams();

		HashedString GetBatchGroupID(bool isEditorWindow = false);

		HashedString GetBatchGroupIDOverride();

		KAnimBatch GetBatch();

		void SetBatch(KAnimBatch id);

		Vector2I GetCellXY();

		float GetZ();

		int GetLayer();

		string GetName();

		bool IsActive();

		bool IsVisible();

		bool IsAlwaysVisible();

		Vector4 GetPositionData();

		int GetCurrentNumFrames();

		int GetFirstFrameIndex();

		int GetCurrentFrameIndex();

		Matrix2x3 GetTransformMatrix();

		KBatchedAnimInstanceData GetBatchInstanceData();

		KAnimBatchGroup.MaterialType GetMaterialType();

		bool ApplySymbolOverrides();
	}

	public static readonly Dictionary<PostProcessingEffects, string> ShaderNameForPostProcessingEffect = new Dictionary<PostProcessingEffects, string> { [PostProcessingEffects.TemperatureOverlay] = "Klei/BatchedAnimationPstTemperature" };
}
