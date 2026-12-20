using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;

namespace PingPongMonkey;

public class ChampionMonkey : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => BOTTOM;
    public override int Tier => 4;
    public override int Cost => 6000;
    public override string Icon => "Bottom4";
    public override string Description =>
        "Deals 4 extra damage to MOAB-class Bloons!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var projectile =
            towerModel.GetAttackModel().weapons[0].projectile;

        ProjectileModelBehaviorExt.AddBehavior<DamageModifierForTagModel>(
            projectile,
            new DamageModifierForTagModel(
                "ChampionMonkey_MoabDamage",
                "Moabs",
                1f,
                4f,
                false,
                false,
                false
            )
        );

        projectile.hasDamageModifiers = true;
    }
}