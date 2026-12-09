public class FacingSystem
{
    public bool TrySetFacing(Entity entity, Direction facing)
    {
        if (entity.Has<Dead>())
            return false;

        Transform transform = entity.Get<Transform>();
        transform.Facing = facing;

        return true;
    }
}