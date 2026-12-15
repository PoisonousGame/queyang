using System;
using System.Collections.Generic;

[Serializable]
public class AttackProperties
{
	public enum DamageType
	{
		Standard = 0
	}

	public enum TargetType
	{
		Single = 0,
		AreaOfEffect = 1
	}

	public Weapon attacker;

	public DamageType damageType;

	public TargetType targetType;

	public float base_damage_min;

	public float base_damage_max;

	public int maxHits;

	public float aoe_radius = 2f;

	public List<AttackEffect> effects;
}
