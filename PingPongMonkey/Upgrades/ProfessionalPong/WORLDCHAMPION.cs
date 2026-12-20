using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;

namespace PingPongMonkey;

public class WorldChampion : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => BOTTOM;
    public override int Tier => 5;
    public override int Cost => 26000;
    public override string Icon => "Bottom5";
    public override string Description =>
        "The ultimate pong champion! Gains 50% range and 12 extra MOAB damage!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();

        towerModel.range *= 1.5f;
        attack.range *= 1.5f;

        var projectile = attack.weapons[0].projectile;

        ProjectileModelBehaviorExt.AddBehavior<DamageModifierForTagModel>(
            projectile,
            new DamageModifierForTagModel(
                "WorldChampion_MoabDamage",
                "Moabs",
                1f,
                12f,
                false,
                false,
                false
            )
        );

        projectile.hasDamageModifiers = true;
    }
}