using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Unity;

namespace PingPongMonkey;

public class TrickShots : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => MIDDLE;
    public override int Tier => 3;
    public override int Cost => 2200;
    public override string Icon => "Middle3";
    public override string Description =>
        "Ping-pong balls seek out nearby Bloons!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var projectile =
            towerModel.GetAttackModel().weapons[0].projectile;

        // Get the Ninja Monkey's Seeking Shuriken model (0-0-1).
        var ninja = Game.instance.model.GetTower(
            TowerType.NinjaMonkey, 0, 0, 1
        );

        var ninjaProjectile =
            ninja.GetAttackModel().weapons[0].projectile;

        // Copy its homing behavior.
        var homingBehavior =
            ProjectileModelBehaviorExt.GetBehavior<TrackTargetModel>(
                ninjaProjectile
            );

        if (homingBehavior != null &&
            ProjectileModelBehaviorExt.GetBehavior<TrackTargetModel>(projectile) == null)
        {
            var copiedBehavior =
                ModelExt.Duplicate<TrackTargetModel>(homingBehavior);

            ProjectileModelBehaviorExt.AddBehavior<TrackTargetModel>(
                projectile,
                copiedBehavior
            );
        }
    }
}