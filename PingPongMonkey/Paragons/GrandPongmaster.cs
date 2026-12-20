using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Unity;

namespace PingPongMonkey;

public class GrandPongmaster : ModParagonUpgrade<PingPongMonkeyTower>
{
    public override int Cost => 500000;

    public override string DisplayName =>
        "The Grand Pongmaster";

    public override string Description =>
        "The ultimate ping-pong champion! Launches a massive ricocheting ball!";

    // Paragon icon
    public override string Icon => "Paragon";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var weapon = attack.weapons[0];
        var projectile = weapon.projectile;

        projectile.ApplyDisplay<PingPongBallDisplay>();

        // Paragon attack speed: 0.25 seconds.
        weapon.Rate = 0.25f;

        // Paragon range.
        towerModel.range = 100;
        attack.range = 100;

        // One massive ball per attack.
        weapon.emission = new ArcEmissionModel(
            "GrandPongmaster_Emission",
            1,
            0,
            0,
            null,
            false,
            false
        );

        // Initial ball damage and maximum hits.
        projectile.GetDamageModel().damage = 100;
        projectile.pierce = 50;

        // Copy the actual Glaive Ricochet bounce behavior.
        var glaiveRicochet = Game.instance.model.GetTower(
            TowerType.BoomerangMonkey, 3, 0, 0
        );

        var glaiveProjectile =
            glaiveRicochet.GetAttackModel().weapons[0].projectile;

        var originalBounce =
            glaiveProjectile.GetBehavior<RetargetOnContactModel>();

        if (originalBounce != null)
        {
            var bounce =
                ModelExt.Duplicate<RetargetOnContactModel>(originalBounce);

            bounce.distance = 180;

            if (projectile.GetBehavior<RetargetOnContactModel>() == null)
            {
                projectile.AddBehavior(bounce);
            }
        }
    }
}