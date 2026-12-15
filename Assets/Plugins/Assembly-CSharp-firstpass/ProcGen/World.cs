using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Klei;

namespace ProcGen
{
	[Serializable]
	[DebuggerDisplay("{name} - worldSize = {worldsize}")]
	public class World : IHasDlcRestrictions
	{
		public enum WorldCategory
		{
			Asteroid = 0,
			Moon = 1
		}

		public enum Skip
		{
			Never = 0,
			False = Never,
			Always = 99,
			True = Always,
			EditorOnly = 100
		}

		public enum LayoutMethod
		{
			Default = 0,
			VoronoiTree = Default,
			PowerTree = 1
		}

		[Serializable]
		public class TraitRule
		{
			public int min { get; private set; }

			public int max { get; private set; }

			public List<string> requiredTags { get; private set; }

			public List<string> specificTraits { get; private set; }

			public List<string> forbiddenTags { get; private set; }

			public List<string> forbiddenTraits { get; private set; }

			public TraitRule()
			{
			}

			public TraitRule(int min, int max)
			{
				this.min = min;
				this.max = max;
			}

			public void Validate()
			{
				if (specificTraits != null)
				{
					DebugUtil.DevAssert(requiredTags == null, "TraitRule using specificTraits does not support requiredTags");
					DebugUtil.DevAssert(forbiddenTags == null, "TraitRule using specificTraits does not support forbiddenTags");
					DebugUtil.DevAssert(forbiddenTraits == null, "TraitRule using specificTraits does not support forbiddenTraits");
				}
			}
		}

		[Serializable]
		public class ModifyLayoutTagsRule
		{
			public List<string> addTags { get; private set; }

			public List<string> removeTags { get; private set; }

			public List<AllowedCellsFilter> allowedCellsFilter { get; private set; }

			public ModifyLayoutTagsRule()
			{
				addTags = new List<string>();
				removeTags = new List<string>();
				allowedCellsFilter = new List<AllowedCellsFilter>();
			}
		}

		[Serializable]
		[DebuggerDisplay("{listRule}, someCount = {someCount}, moreCount = {moreCount}, priority = {priority}")]
		public class TemplateSpawnRules
		{
			public enum ListRule
			{
				GuaranteeOne = 0,
				GuaranteeSome = 1,
				GuaranteeSomeTryMore = 2,
				GuaranteeAll = 3,
				GuaranteeRange = 4,
				TryOne = 5,
				TrySome = 6,
				TryRange = 7,
				TryAll = 8
			}

			public string ruleId { get; private set; }

			public List<string> names { get; private set; }

			public ListRule listRule { get; private set; }

			public int someCount { get; private set; }

			public int moreCount { get; private set; }

			public Vector2I range { get; private set; }

			public int times { get; private set; }

			public float priority { get; private set; }

			public bool allowDuplicates { get; private set; }

			public bool allowExtremeTemperatureOverlap { get; private set; }

			public bool allowNearStart { get; private set; }

			public bool useRelaxedFiltering { get; private set; }

			public Vector2I overrideOffset { get; set; }

			public Vector2I overridePlacement { get; set; }

			public List<AllowedCellsFilter> allowedCellsFilter { get; private set; }

			public TemplateSpawnRules()
			{
				times = 1;
				allowedCellsFilter = new List<AllowedCellsFilter>();
				allowDuplicates = false;
				useRelaxedFiltering = false;
				overrideOffset = Vector2I.zero;
				overridePlacement = Vector2I.minusone;
			}

			public bool IsGuaranteeRule()
			{
				return listRule switch
				{
					ListRule.GuaranteeOne => true, 
					ListRule.GuaranteeSome => true, 
					ListRule.GuaranteeSomeTryMore => true, 
					ListRule.GuaranteeRange => true, 
					ListRule.GuaranteeAll => true, 
					_ => false, 
				};
			}
		}

		[Serializable]
		[DebuggerDisplay("command = {command}, tag = {tag}, minDistance = {minDistance}, maxDistance = {maxDistance}")]
		public class AllowedCellsFilter : IComparable<AllowedCellsFilter>
		{
			public enum TagCommand
			{
				Default = 0,
				AtTag = 1,
				NotAtTag = 2,
				DistanceFromTag = 3
			}

			public enum Command
			{
				Clear = 0,
				Replace = 1,
				UnionWith = 2,
				IntersectWith = 3,
				ExceptWith = 4,
				SymmetricExceptWith = 5,
				All = 6
			}

			public TagCommand tagcommand { get; private set; }

			public string tag { get; private set; }

			public int minDistance { get; private set; }

			public int maxDistance { get; private set; }

			public Command command { get; private set; }

			public List<Temperature.Range> temperatureRanges { get; private set; }

			public List<SubWorld.ZoneType> zoneTypes { get; private set; }

			public List<string> subworldNames { get; private set; }

			public int sortOrder { get; private set; }

			public bool ignoreIfMissingTag { get; set; }

			public AllowedCellsFilter()
			{
				temperatureRanges = new List<Temperature.Range>();
				zoneTypes = new List<SubWorld.ZoneType>();
				subworldNames = new List<string>();
				command = Command.Replace;
				ignoreIfMissingTag = false;
				sortOrder = 0;
			}

			public void Validate(string parentFile, List<WeightedSubworldName> parentCachedFiles)
			{
				if (subworldNames == null)
				{
					return;
				}
				foreach (string subworld in subworldNames)
				{
					if (!subworld.StartsWith("("))
					{
						DebugUtil.DevAssert(parentCachedFiles.Any((WeightedSubworldName val) => val.name == subworld), "World " + parentFile + ": should include " + subworld + " in its subworldFiles since it's used in a command");
						DebugUtil.DevAssert(FileSystem.FileExists(SettingsCache.RewriteWorldgenPathYaml(subworld)), "World " + parentFile + ": Incorrect subworldFile " + subworld);
					}
				}
			}

			public int CompareTo(AllowedCellsFilter other)
			{
				return sortOrder.CompareTo(other.sortOrder);
			}
		}

		[Serializable]
		[DebuggerDisplay("name = {name}, minCount = {minCount}, maxCount = {maxCount}")]
		public class SubworldMixingRule
		{
			public string name { get; private set; }

			public int minCount { get; private set; }

			public int maxCount { get; private set; }

			public List<string> forbiddenTags { get; private set; }

			public List<string> requiredTags { get; private set; }

			public SubworldMixingRule()
			{
				forbiddenTags = new List<string>();
				requiredTags = new List<string>();
				maxCount = int.MaxValue;
				minCount = 0;
			}
		}

		public string filePath;

		[NonSerialized]
		public bool isModded;

		[NonSerialized]
		public List<string> generatedSubworlds;

		public string name { get; private set; }

		public string description { get; private set; }

		public string[] nameTables { get; private set; }

		public string[] overrideName { get; private set; }

		public string asteroidIcon { get; private set; }

		public float iconScale { get; private set; }

		public List<string> worldTags { get; set; }

		public string dlcIdFrom { get; set; }

		public string[] requiredDlcIds { get; set; }

		public string[] forbiddenDlcIds { get; set; }

		public bool disableWorldTraits { get; private set; }

		public List<TraitRule> worldTraitRules { get; private set; }

		public float worldTraitScale { get; private set; }

		public Skip skip { get; private set; }

		public bool moduleInterior { get; private set; }

		public WorldCategory category { get; private set; }

		public Vector2I worldsize { get; private set; }

		public int hiddenY { get; private set; }

		public DefaultSettings defaultsOverrides { get; private set; }

		public LayoutMethod layoutMethod { get; private set; }

		public List<WeightedSubworldName> subworldFiles { get; private set; }

		public List<AllowedCellsFilter> unknownCellsAllowedSubworlds { get; private set; }

		public List<SubworldMixingRule> subworldMixingRules { get; private set; }

		public List<ModifyLayoutTagsRule> modifyLayoutTags { get; private set; }

		public string startSubworldName { get; private set; }

		public string startingBaseTemplate { get; set; }

		public MinMax startingBasePositionHorizontal { get; private set; }

		public MinMax startingBasePositionVertical { get; private set; }

		public Dictionary<string, int> globalFeatures { get; private set; }

		public List<TemplateSpawnRules> worldTemplateRules { get; private set; }

		public List<string> seasons { get; private set; }

		public List<string> fixedTraits { get; private set; }

		public bool adjacentTemporalTear { get; private set; }

		public string GetProperName()
		{
			if (!Strings.TryGet(name, out var result))
			{
				return name;
			}
			return result.String;
		}

		public string GetProperDescription()
		{
			if (!Strings.TryGet(description, out var result))
			{
				return description;
			}
			return result.String;
		}

		public World()
		{
			subworldFiles = new List<WeightedSubworldName>();
			unknownCellsAllowedSubworlds = new List<AllowedCellsFilter>();
			subworldMixingRules = new List<SubworldMixingRule>();
			startingBasePositionHorizontal = new MinMax(0.5f, 0.5f);
			startingBasePositionVertical = new MinMax(0.5f, 0.5f);
			globalFeatures = new Dictionary<string, int>();
			seasons = new List<string>();
			fixedTraits = new List<string>();
			category = WorldCategory.Asteroid;
			worldTraitScale = 1f;
			iconScale = 1f;
			worldTags = new List<string>();
			worldTraitRules = new List<TraitRule>
			{
				new TraitRule(2, 4)
			};
			worldTemplateRules = new List<TemplateSpawnRules>();
			modifyLayoutTags = new List<ModifyLayoutTagsRule>();
		}

		public void ReplaceSeasons(List<string> seasons)
		{
			this.seasons = new List<string>(seasons);
		}

		public void ModStartLocation(MinMax hMod, MinMax vMod)
		{
			MinMax minMax = startingBasePositionHorizontal;
			MinMax minMax2 = startingBasePositionVertical;
			minMax.Mod(hMod);
			minMax2.Mod(vMod);
			startingBasePositionHorizontal = minMax;
			startingBasePositionVertical = minMax2;
		}

		public void AddUnknownCellsAllowedSubworlds(List<AllowedCellsFilter> additions)
		{
			unknownCellsAllowedSubworlds.AddRange(additions);
			unknownCellsAllowedSubworlds = unknownCellsAllowedSubworlds.StableSort().ToList();
		}

		public void AddSeasons(List<string> additions)
		{
			seasons.AddRange(additions);
		}

		public void Validate()
		{
			if (unknownCellsAllowedSubworlds != null)
			{
				List<string> usedSubworldFiles = new List<string>();
				subworldFiles.ForEach((WeightedSubworldName x) =>
				{
					usedSubworldFiles.Add(x.name);
				});
				foreach (AllowedCellsFilter unknownCellsAllowedSubworld in unknownCellsAllowedSubworlds)
				{
					unknownCellsAllowedSubworld.Validate(name, subworldFiles);
					if (unknownCellsAllowedSubworld.subworldNames == null)
					{
						continue;
					}
					foreach (string subworldName in unknownCellsAllowedSubworld.subworldNames)
					{
						usedSubworldFiles.Remove(subworldName);
					}
				}
				usedSubworldFiles.Remove(startSubworldName);
				if (usedSubworldFiles.Count > 0)
				{
					DebugUtil.LogWarningArgs("World " + filePath + ": defines subworldNames that are not used in unknownCellsAllowedSubworlds: \n" + string.Join(", ", usedSubworldFiles));
				}
			}
			if (subworldMixingRules != null)
			{
				foreach (SubworldMixingRule subworldMixingRule in subworldMixingRules)
				{
					bool flag = false;
					foreach (AllowedCellsFilter unknownCellsAllowedSubworld2 in unknownCellsAllowedSubworlds)
					{
						if (unknownCellsAllowedSubworld2.subworldNames.Contains(subworldMixingRule.name))
						{
							flag = true;
						}
					}
					if (!flag)
					{
						DebugUtil.LogErrorArgs("World " + filePath + ": defines a subworldMixingRule '" + subworldMixingRule.name + "' but it's not referenced in unknownCellsAllowedSubworlds");
					}
				}
			}
			if (worldTraitRules == null)
			{
				return;
			}
			foreach (TraitRule worldTraitRule in worldTraitRules)
			{
				worldTraitRule.Validate();
			}
		}

		public bool IsValidTrait(WorldTrait trait)
		{
			if (disableWorldTraits)
			{
				return false;
			}
			foreach (TraitRule worldTraitRule in worldTraitRules)
			{
				if (worldTraitRule.specificTraits == null)
				{
					TagSet tagSet = ((worldTraitRule.requiredTags != null) ? new TagSet(worldTraitRule.requiredTags) : null);
					TagSet tagSet2 = ((worldTraitRule.forbiddenTags != null) ? new TagSet(worldTraitRule.forbiddenTags) : null);
					if ((tagSet == null || trait.traitTagsSet.ContainsAll(tagSet)) && (tagSet2 == null || !trait.traitTagsSet.ContainsOne(tagSet2)) && (worldTraitRule.forbiddenTraits == null || !worldTraitRule.forbiddenTraits.Contains(trait.filePath)) && trait.IsValid(this, logErrors: false))
					{
						return true;
					}
				}
			}
			return false;
		}

		public string[] GetRequiredDlcIds()
		{
			return requiredDlcIds;
		}

		public string[] GetForbiddenDlcIds()
		{
			return forbiddenDlcIds;
		}
	}
}
