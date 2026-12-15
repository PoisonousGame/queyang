using System.Collections.Generic;
using System.Diagnostics;
using ObjectCloner;
using UnityEngine;

namespace ProcGen
{
	[DebuggerDisplay("{world.name}")]
	public class MutatedWorldData
	{
		public World world;

		public List<WorldTrait> worldTraits;

		public List<WorldTrait> storyTraits;

		public Dictionary<string, SubWorld> subworlds;

		public Dictionary<string, FeatureSettings> features;

		public TerrainElementBandSettings biomes;

		public MobSettings mobs;

		public List<WorldTrait> storyTraitCandidates;

		public MutatedWorldData(World world, List<WorldTrait> worldTraits, List<WorldTrait> storyTraits)
		{
			this.world = SerializingCloner.Copy(world);
			this.worldTraits = new List<WorldTrait>();
			if (worldTraits != null)
			{
				this.worldTraits.AddRange(worldTraits);
			}
			this.storyTraits = new List<WorldTrait>();
			if (storyTraits != null)
			{
				this.storyTraits.AddRange(storyTraits);
			}
			storyTraitCandidates = new List<WorldTrait>();
			SettingsCache.CloneInToNewWorld(this);
			ApplyWorldTraits();
			foreach (ElementBandConfiguration value in biomes.BiomeBackgroundElementBandConfigurations.Values)
			{
				value.ConvertBandSizeToMaxSize();
			}
		}

		public void AddWorldTemplateRules(List<World.TemplateSpawnRules> rules)
		{
			foreach (World.TemplateSpawnRules rule in rules)
			{
				world.worldTemplateRules.Add(rule);
			}
		}

		private void ApplyWorldTraits()
		{
			foreach (WorldTrait worldTrait in worldTraits)
			{
				ApplyTrait(worldTrait);
			}
		}

		private void ApplyTrait(WorldTrait trait)
		{
			world.ModStartLocation(trait.startingBasePositionHorizontalMod, trait.startingBasePositionVerticalMod);
			foreach (WeightedSubworldName additionalSubworldFile in trait.additionalSubworldFiles)
			{
				world.subworldFiles.Add(additionalSubworldFile);
			}
			world.AddUnknownCellsAllowedSubworlds(trait.additionalUnknownCellFilters);
			foreach (KeyValuePair<string, int> globalFeatureMod in trait.globalFeatureMods)
			{
				if (!world.globalFeatures.ContainsKey(globalFeatureMod.Key))
				{
					world.globalFeatures[globalFeatureMod.Key] = 0;
				}
				int num = Mathf.FloorToInt(world.worldTraitScale * (float)globalFeatureMod.Value);
				world.globalFeatures[globalFeatureMod.Key] += num;
			}
			foreach (string rule in trait.removeWorldTemplateRulesById)
			{
				world.worldTemplateRules.RemoveAll((World.TemplateSpawnRules x) => x.ruleId == rule);
			}
			foreach (World.TemplateSpawnRules additionalWorldTemplateRule in trait.additionalWorldTemplateRules)
			{
				world.worldTemplateRules.Add(additionalWorldTemplateRule);
			}
			foreach (KeyValuePair<string, ElementBandConfiguration> biomeBackgroundElementBandConfiguration in biomes.BiomeBackgroundElementBandConfigurations)
			{
				foreach (ElementGradient item in biomeBackgroundElementBandConfiguration.Value)
				{
					foreach (WorldTrait.ElementBandModifier elementBandModifier in trait.elementBandModifiers)
					{
						if (elementBandModifier.element == item.content)
						{
							item.Mod(elementBandModifier);
						}
					}
				}
			}
		}
	}
}
