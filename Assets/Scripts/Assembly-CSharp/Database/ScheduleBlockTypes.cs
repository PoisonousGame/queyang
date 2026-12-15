using STRINGS;
using UnityEngine;

namespace Database
{
	public class ScheduleBlockTypes : ResourceSet<ScheduleBlockType>
	{
		public ScheduleBlockType Sleep;

		public ScheduleBlockType Eat;

		public ScheduleBlockType Work;

		public ScheduleBlockType Hygiene;

		public ScheduleBlockType Recreation;

		public ScheduleBlockTypes(ResourceSet parent)
			: base("ScheduleBlockTypes", parent)
		{
			Sleep = Add(new ScheduleBlockType("Sleep", this, UI.SCHEDULEBLOCKTYPES.SLEEP.NAME, UI.SCHEDULEBLOCKTYPES.SLEEP.DESCRIPTION, new Color(251f / 255f, 253f / 255f, 69f / 255f)));
			Eat = Add(new ScheduleBlockType("Eat", this, UI.SCHEDULEBLOCKTYPES.EAT.NAME, UI.SCHEDULEBLOCKTYPES.EAT.DESCRIPTION, new Color(206f / 255f, 135f / 255f, 29f / 255f)));
			Work = Add(new ScheduleBlockType("Work", this, UI.SCHEDULEBLOCKTYPES.WORK.NAME, UI.SCHEDULEBLOCKTYPES.WORK.DESCRIPTION, new Color(239f / 255f, 33f / 255f, 33f / 255f)));
			Hygiene = Add(new ScheduleBlockType("Hygiene", this, UI.SCHEDULEBLOCKTYPES.HYGIENE.NAME, UI.SCHEDULEBLOCKTYPES.HYGIENE.DESCRIPTION, new Color(117f / 255f, 45f / 255f, 88f / 255f)));
			Recreation = Add(new ScheduleBlockType("Recreation", this, UI.SCHEDULEBLOCKTYPES.RECREATION.NAME, UI.SCHEDULEBLOCKTYPES.RECREATION.DESCRIPTION, new Color(117f / 255f, 95f / 255f, 48f / 255f)));
		}
	}
}
