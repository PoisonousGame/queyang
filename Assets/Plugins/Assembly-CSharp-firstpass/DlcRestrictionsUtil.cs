public static class DlcRestrictionsUtil
{
	public class TemporaryHelperObject : IHasDlcRestrictions
	{
		public string[] requiredDlcIds;

		public string[] forbiddenDlcIds;

		public string[] GetRequiredDlcIds()
		{
			return requiredDlcIds;
		}

		public string[] GetForbiddenDlcIds()
		{
			return forbiddenDlcIds;
		}

		public TemporaryHelperObject(string[] requiredDlcIds, string[] forbiddenDlcIds)
		{
			this.requiredDlcIds = requiredDlcIds;
			this.forbiddenDlcIds = forbiddenDlcIds;
		}
	}

	private static TemporaryHelperObject _sharedRestrictionTemporaryHelper = new TemporaryHelperObject(null, null);

	public static bool HasAnyRestrictions(IHasDlcRestrictions restrictions)
	{
		if (restrictions.GetRequiredDlcIds() != null && restrictions.GetRequiredDlcIds().Length != 0)
		{
			return true;
		}
		if (restrictions.GetAnyRequiredDlcIds() != null && restrictions.GetAnyRequiredDlcIds().Length != 0)
		{
			return true;
		}
		if (restrictions.GetForbiddenDlcIds() != null && restrictions.GetForbiddenDlcIds().Length != 0)
		{
			return true;
		}
		return false;
	}

	public static string[] GetRequiredDlcsOrNull(IHasDlcRestrictions hasDlcRestrictions)
	{
		return hasDlcRestrictions?.GetRequiredDlcIds();
	}

	public static string[] GetForbiddenDlcIdsOrNull(IHasDlcRestrictions hasDlcRestrictions)
	{
		return hasDlcRestrictions?.GetForbiddenDlcIds();
	}

	public static TemporaryHelperObject GetTransientHelperObject(string[] requiredDlcIds, string[] forbiddenDlcIds)
	{
		_sharedRestrictionTemporaryHelper.requiredDlcIds = requiredDlcIds;
		_sharedRestrictionTemporaryHelper.forbiddenDlcIds = forbiddenDlcIds;
		return _sharedRestrictionTemporaryHelper;
	}

	public static TemporaryHelperObject GetTransientHelperObjectFromAllowList(string[] allowList)
	{
		DlcManager.ConvertAvailableToRequireAndForbidden(allowList, out var requiredDlcIds, out var forbiddenDlcIds);
		_sharedRestrictionTemporaryHelper.requiredDlcIds = requiredDlcIds;
		_sharedRestrictionTemporaryHelper.forbiddenDlcIds = forbiddenDlcIds;
		return _sharedRestrictionTemporaryHelper;
	}
}
