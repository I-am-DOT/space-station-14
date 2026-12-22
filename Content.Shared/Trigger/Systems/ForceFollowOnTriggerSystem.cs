using Content.Shared.Follower;
using Content.Shared.Trigger.Components.Effects;
using Content.Shared.Trigger.Components.Triggers;


namespace Content.Shared.Trigger.Systems;

public sealed partial class ForceFollowOnTriggerSystem : XOnTriggerSystem<ForceFollowOnTriggerComponent>
{
    [Dependency] private FollowerSystem _followerSystem = default!;

    protected override void OnTrigger(Entity<ForceFollowOnTriggerComponent> ent, EntityUid target, ref TriggerEvent args)
    {
        if (args.User is not { } user)
            return;
        _followerSystem.StartFollowingEntity(target, args.User);
        args.Handled = true;
    }
}
