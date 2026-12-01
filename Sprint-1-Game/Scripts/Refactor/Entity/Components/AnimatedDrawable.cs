public class AnimatedDrawable : IComponent
{
    public string IdleAnimationKey { get; }
    public string MoveAnimationKey { get; }
    public string GrowthAnimationKey { get; }

    public AnimationState CurrentState { get; set; }

    public AnimatedDrawable(
        string idleAnimationKey,
        string moveAnimationKey = null,
        string growthAnimationKey = null)
    {
        IdleAnimationKey = idleAnimationKey;
        MoveAnimationKey = moveAnimationKey;
        GrowthAnimationKey = growthAnimationKey;

        CurrentState = AnimationState.Idle;
    }

    public string GetCurrentAnimationKey()
    {
        return CurrentState switch
        {
            AnimationState.Idle => IdleAnimationKey,
            AnimationState.Move => MoveAnimationKey ?? IdleAnimationKey,
            AnimationState.Growth => GrowthAnimationKey ?? IdleAnimationKey,
            _ => IdleAnimationKey
        };
    }

    public IComponent Clone()
    {
        return new AnimatedDrawable(
            IdleAnimationKey,
            MoveAnimationKey,
            GrowthAnimationKey)
        {
            CurrentState = CurrentState
        };
    }
}