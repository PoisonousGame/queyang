using System.Collections.Generic;
using Klei.AI;
using TUNING;
using UnityEngine;

namespace Database
{
	public class Amounts : ResourceSet<Amount>
	{
		public Amount Stamina;

		public Amount Calories;

		public Amount ImmuneLevel;

		public Amount Breath;

		public Amount Stress;

		public Amount Toxicity;

		public Amount Bladder;

		public Amount Decor;

		public Amount RadiationBalance;

		public Amount BionicOxygenTank;

		public Amount BionicOil;

		public Amount BionicGunk;

		public Amount BionicInternalBattery;

		public Amount Temperature;

		public Amount CritterTemperature;

		public Amount HitPoints;

		public Amount AirPressure;

		public Amount Maturity;

		public Amount Maturity2;

		public Amount OldAge;

		public Amount Age;

		public Amount Fertilization;

		public Amount Illumination;

		public Amount Irrigation;

		public Amount Fertility;

		public Amount Viability;

		public Amount PowerCharge;

		public Amount Wildness;

		public Amount Incubation;

		public Amount ScaleGrowth;

		public Amount ElementGrowth;

		public Amount Beckoning;

		public Amount MilkProduction;

		public Amount Moisture;

		public Amount Mucus;

		public Amount InternalBattery;

		public Amount InternalChemicalBattery;

		public Amount InternalBioBattery;

		public Amount InternalElectroBank;

		public Amount Rot;

		public void Load()
		{
			Stamina = CreateAmount("Stamina", 0f, 100f, show_max: false, Units.Flat, 0.35f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_stamina", "attribute_stamina", "mod_stamina");
			Stamina.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Percent, GameUtil.TimeSlice.PerCycle));
			Calories = CreateAmount("Calories", 0f, 0f, show_max: false, Units.Flat, 4000f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_calories", "attribute_calories", "mod_calories");
			Calories.SetDisplayer(new CaloriesDisplayer());
			Breath = CreateAmount("Breath", 0f, 100f, show_max: true, Units.Flat, 0.5f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_breath", null, "mod_breath");
			StandardAmountDisplayer standardAmountDisplayer = new StandardAmountDisplayer(GameUtil.UnitClass.SimpleInteger, GameUtil.TimeSlice.PerSecond);
			standardAmountDisplayer.SetDeltaFormatter(new StandardAttributeFormatter(GameUtil.UnitClass.SimpleFloat, GameUtil.TimeSlice.PerSecond));
			Breath.SetDisplayer(standardAmountDisplayer);
			Breath.maxAttribute.SetFormatter(new StandardAttributeFormatter(GameUtil.UnitClass.SimpleInteger, GameUtil.TimeSlice.None));
			Stress = CreateAmount("Stress", 0f, 100f, show_max: false, Units.Flat, 0.5f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_stress", "attribute_stress", "mod_stress");
			Stress.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			Toxicity = CreateAmount("Toxicity", 0f, 100f, show_max: true, Units.Flat, 0.5f, show_in_ui: true, "STRINGS.DUPLICANTS");
			Toxicity.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Percent, GameUtil.TimeSlice.PerCycle));
			Bladder = CreateAmount("Bladder", 0f, 100f, show_max: false, Units.Flat, 0.5f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_bladder", null, "mod_bladder");
			Bladder.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Percent, GameUtil.TimeSlice.PerCycle));
			Decor = CreateAmount("Decor", -1000f, 1000f, show_max: false, Units.Flat, 1f / 60f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_decor", null, "mod_decor");
			Decor.SetDisplayer(new DecorDisplayer());
			RadiationBalance = CreateAmount("RadiationBalance", 0f, 10000f, show_max: false, Units.Flat, 0.5f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_radiation", null, "mod_health");
			RadiationBalance.SetDisplayer(new RadiationBalanceDisplayer());
			Temperature = CreateAmount("Temperature", 0f, 10000f, show_max: false, Units.Kelvin, 0.5f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_temperature");
			Temperature.SetDisplayer(new DuplicantTemperatureDeltaAsEnergyAmountDisplayer(GameUtil.UnitClass.Temperature, GameUtil.TimeSlice.PerSecond));
			CritterTemperature = CreateAmount("CritterTemperature", 0f, 10000f, show_max: false, Units.Kelvin, 0.5f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_temperature");
			CritterTemperature.SetDisplayer(new CritterTemperatureDeltaAsEnergyAmountDisplayer(GameUtil.UnitClass.Temperature, GameUtil.TimeSlice.PerSecond));
			HitPoints = CreateAmount("HitPoints", 0f, 0f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_hitpoints", "attribute_hitpoints", "mod_health");
			HitPoints.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.SimpleInteger, GameUtil.TimeSlice.PerCycle, null, GameUtil.IdentityDescriptorTense.Possessive));
			AirPressure = CreateAmount("AirPressure", 0f, 1E+09f, show_max: false, Units.Flat, 0f, show_in_ui: true, "STRINGS.CREATURES");
			AirPressure.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Mass, GameUtil.TimeSlice.PerSecond));
			Maturity = CreateAmount("Maturity", 0f, 0f, show_max: true, Units.Flat, 0.0009166667f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_maturity");
			Maturity.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Cycles, GameUtil.TimeSlice.None));
			Maturity2 = CreateAmount("Maturity2", 0f, 0f, show_max: true, Units.Flat, 0.0009166667f, show_in_ui: true, show_delta_in_ui: false, "STRINGS.CREATURES", "ui_icon_maturity");
			Maturity2.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Cycles, GameUtil.TimeSlice.None));
			OldAge = CreateAmount("OldAge", 0f, 0f, show_max: false, Units.Flat, 0f, show_in_ui: false, "STRINGS.CREATURES");
			Fertilization = CreateAmount("Fertilization", 0f, 100f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.CREATURES");
			Fertilization.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Percent, GameUtil.TimeSlice.PerSecond));
			Fertility = CreateAmount("Fertility", 0f, 100f, show_max: true, Units.Flat, 0.008375f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_fertility");
			Fertility.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			Wildness = CreateAmount("Wildness", 0f, 100f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_wildness");
			Wildness.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			Incubation = CreateAmount("Incubation", 0f, 100f, show_max: true, Units.Flat, 0.01675f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_incubation");
			Incubation.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			Viability = CreateAmount("Viability", 0f, 100f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_viability");
			Viability.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			PowerCharge = CreateAmount("PowerCharge", 0f, 100f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.CREATURES");
			PowerCharge.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			Age = CreateAmount("Age", 0f, 0f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_age");
			Age.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.SimpleInteger, GameUtil.TimeSlice.PerCycle));
			Irrigation = CreateAmount("Irrigation", 0f, 1f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.CREATURES");
			Irrigation.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Percent, GameUtil.TimeSlice.PerSecond));
			ImmuneLevel = CreateAmount("ImmuneLevel", 0f, DUPLICANTSTATS.STANDARD.BaseStats.IMMUNE_LEVEL_MAX, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_immunelevel", "attribute_immunelevel");
			ImmuneLevel.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			Rot = CreateAmount("Rot", 0f, 0f, show_max: false, Units.Flat, 0f, show_in_ui: true, "STRINGS.CREATURES");
			Rot.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			Illumination = CreateAmount("Illumination", 0f, 1f, show_max: false, Units.Flat, 0f, show_in_ui: true, "STRINGS.CREATURES");
			Illumination.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.SimpleFloat, GameUtil.TimeSlice.None));
			ScaleGrowth = CreateAmount("ScaleGrowth", 0f, 100f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_scale_growth");
			ScaleGrowth.SetDisplayer(new ScaleGrowthDisplayer(GameUtil.TimeSlice.PerCycle));
			MilkProduction = CreateAmount("MilkProduction", 0f, 100f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_milk_production");
			MilkProduction.SetDisplayer(new MilkProductionDisplayer(GameUtil.TimeSlice.PerCycle, new Dictionary<Tag, string> { 
			{
				SimHashes.Ink.CreateTag(),
				"ui_icon_gunk"
			} }));
			ElementGrowth = CreateAmount("ElementGrowth", 0f, 100f, show_max: true, Units.Flat, 0.1675f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_scale_growth");
			ElementGrowth.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			Beckoning = CreateAmount("Beckoning", 0f, 100f, show_max: true, Units.Flat, 100.5f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_moo");
			Beckoning.SetDisplayer(new AsPercentAmountDisplayer(GameUtil.TimeSlice.PerCycle));
			BionicOxygenTank = CreateAmount("BionicOxygenTank", 0f, BionicOxygenTankMonitor.OXYGEN_TANK_CAPACITY_KG, show_max: true, Units.Flat, 60f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_oxygentank");
			BionicOxygenTank.SetDisplayer(new BionicOxygenTankDisplayer(GameUtil.UnitClass.Mass, GameUtil.TimeSlice.PerSecond));
			BionicOxygenTank.debugSetValue = (AmountInstance instance, float val) =>
			{
				BionicOxygenTankMonitor.Instance sMI = instance.gameObject.GetSMI<BionicOxygenTankMonitor.Instance>();
				if (sMI != null)
				{
					float availableOxygen = sMI.AvailableOxygen;
					if (val >= availableOxygen)
					{
						float mass = val - availableOxygen;
						sMI.AddGas(SimHashes.Oxygen, mass, 6282.4497f);
					}
					else
					{
						float amount = Mathf.Min(availableOxygen - val, availableOxygen);
						sMI.storage.ConsumeAndGetDisease(GameTags.Breathable, amount, out var _, out var _, out var _);
					}
				}
				else
				{
					instance.SetValue(val);
				}
			};
			BionicInternalBattery = CreateAmount("BionicInternalBattery", 0f, 480000f, show_max: true, Units.Flat, 4000f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_battery");
			BionicInternalBattery.SetDisplayer(new BionicBatteryDisplayer());
			BionicInternalBattery.debugSetValue = (AmountInstance instance, float val) =>
			{
				BionicBatteryMonitor.Instance sMI = instance.gameObject.GetSMI<BionicBatteryMonitor.Instance>();
				if (sMI != null)
				{
					float currentCharge = sMI.CurrentCharge;
					if (val >= currentCharge)
					{
						float joules = val - currentCharge;
						sMI.DebugAddCharge(joules);
					}
					else
					{
						float joules2 = currentCharge - val;
						sMI.ConsumePower(joules2);
					}
				}
				else
				{
					instance.SetValue(val);
				}
			};
			BionicOil = CreateAmount("BionicOil", 0f, 200f, show_max: true, Units.Flat, 0.5f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_liquid");
			BionicOil.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Mass, GameUtil.TimeSlice.PerCycle));
			BionicGunk = CreateAmount("BionicGunk", 0f, GunkMonitor.GUNK_CAPACITY, show_max: false, Units.Flat, 0.5f, show_in_ui: true, "STRINGS.DUPLICANTS", "ui_icon_gunk");
			BionicGunk.SetDisplayer(new BionicGunkDisplayer(GameUtil.TimeSlice.PerCycle));
			InternalBattery = CreateAmount("InternalBattery", 0f, 0f, show_max: true, Units.Flat, 4000f, show_in_ui: true, "STRINGS.ROBOTS", "ui_icon_battery");
			InternalBattery.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Energy, GameUtil.TimeSlice.PerSecond));
			InternalChemicalBattery = CreateAmount("InternalChemicalBattery", 0f, 0f, show_max: true, Units.Flat, 4000f, show_in_ui: true, "STRINGS.ROBOTS", "ui_icon_battery");
			InternalChemicalBattery.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Energy, GameUtil.TimeSlice.PerSecond));
			InternalBioBattery = CreateAmount("InternalBioBattery", 0f, 0f, show_max: true, Units.Flat, 4000f, show_in_ui: true, "STRINGS.ROBOTS", "ui_icon_battery");
			InternalBioBattery.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Energy, GameUtil.TimeSlice.PerSecond));
			InternalElectroBank = CreateAmount("InternalElectroBank", 0f, 0f, show_max: true, Units.Flat, 4000f, show_in_ui: true, "STRINGS.ROBOTS", "ui_icon_battery");
			InternalElectroBank.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Energy, GameUtil.TimeSlice.PerSecond));
			Moisture = CreateAmount("Moisture", 0f, 100f, show_max: false, Units.Flat, 0.35f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_wet");
			Moisture.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Percent, GameUtil.TimeSlice.PerCycle));
			Mucus = CreateAmount("Mucus", 0f, 10f, show_max: false, Units.Flat, 0.35f, show_in_ui: true, "STRINGS.CREATURES", "ui_icon_stamina", "attribute_stamina", "mod_stamina");
			Mucus.SetDisplayer(new StandardAmountDisplayer(GameUtil.UnitClass.Mass, GameUtil.TimeSlice.PerCycle));
		}

		public Amount CreateAmount(string id, float min, float max, bool show_max, Units units, float delta_threshold, bool show_in_ui, string string_root, string uiSprite = null, string thoughtSprite = null, string uiFullColourSprite = null)
		{
			return CreateAmount(id, min, max, show_max, units, delta_threshold, show_in_ui, show_delta_in_ui: true, string_root, uiSprite, thoughtSprite, uiFullColourSprite);
		}

		public Amount CreateAmount(string id, float min, float max, bool show_max, Units units, float delta_threshold, bool show_in_ui, bool show_delta_in_ui, string string_root, string uiSprite = null, string thoughtSprite = null, string uiFullColourSprite = null)
		{
			string text = Strings.Get(string.Format("{1}.STATS.{0}.NAME", id.ToUpper(), string_root.ToUpper()));
			string description = Strings.Get(string.Format("{1}.STATS.{0}.TOOLTIP", id.ToUpper(), string_root.ToUpper()));
			Attribute.Display show_in_ui2 = ((!show_in_ui) ? Attribute.Display.Never : Attribute.Display.Normal);
			Attribute.Display show_in_ui3 = ((!show_delta_in_ui) ? Attribute.Display.Never : Attribute.Display.Normal);
			string text2 = id + "Min";
			string name = (Strings.TryGet(new StringKey(string.Format("{1}.ATTRIBUTES.{0}.NAME", text2.ToUpper(), string_root)), out var result) ? result.String : ("Minimum" + text));
			string attribute_description = (Strings.TryGet(new StringKey(string.Format("{1}.ATTRIBUTES.{0}.DESC", text2.ToUpper(), string_root)), out var result2) ? result2.String : ("Minimum" + text));
			Attribute attribute = new Attribute(id + "Min", name, "", attribute_description, min, show_in_ui2, is_trainable: false, null, null, uiFullColourSprite);
			string text3 = id + "Max";
			string name2 = (Strings.TryGet(new StringKey(string.Format("{1}.ATTRIBUTES.{0}.NAME", text3.ToUpper(), string_root)), out var result3) ? result3.String : ("Maximum" + text));
			string attribute_description2 = (Strings.TryGet(new StringKey(string.Format("{1}.ATTRIBUTES.{0}.DESC", text3.ToUpper(), string_root)), out var result4) ? result4.String : ("Maximum" + text));
			Attribute attribute2 = new Attribute(id + "Max", name2, "", attribute_description2, max, show_in_ui2, is_trainable: false, null, null, uiFullColourSprite);
			string text4 = id + "Delta";
			string name3 = Strings.Get(string.Format("{1}.ATTRIBUTES.{0}.NAME", text4.ToUpper(), string_root));
			string attribute_description3 = Strings.Get(string.Format("{1}.ATTRIBUTES.{0}.DESC", text4.ToUpper(), string_root));
			Attribute attribute3 = new Attribute(text4, name3, "", attribute_description3, 0f, show_in_ui3, is_trainable: false, null, null, uiFullColourSprite);
			Amount amount = new Amount(id, text, description, attribute, attribute2, attribute3, show_max, units, delta_threshold, show_in_ui, uiSprite, thoughtSprite);
			Db.Get().Attributes.Add(attribute);
			Db.Get().Attributes.Add(attribute2);
			Db.Get().Attributes.Add(attribute3);
			Add(amount);
			return amount;
		}
	}
}
