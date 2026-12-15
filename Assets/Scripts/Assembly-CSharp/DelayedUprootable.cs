public class DelayedUprootable : Uprootable
{
	public HashedString deathAnimation;

	public override void Uproot()
	{
		if (deathAnimation.IsValid && TryGetComponent<KBatchedAnimController>(out var component))
		{
			component.Play(deathAnimation);
			component.onAnimComplete += (HashedString anim) =>
			{
				FinalizeUproot();
			};
		}
		else
		{
			FinalizeUproot();
		}
	}

	private void FinalizeUproot()
	{
		base.Uproot();
	}
}
