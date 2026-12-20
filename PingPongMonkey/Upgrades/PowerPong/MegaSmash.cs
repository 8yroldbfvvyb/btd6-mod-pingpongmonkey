
using BTD_Mod_Helper.Api.Helpers;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;

using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack;

using Il2CppInterop.Runtime.InteropTypes.Arrays;

using Il2CppAssets.Scripts.Unity;

namespace PingPongMonkey;

public class MegaSmash : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => TOP;
    public override string Icon => "Top4";
    public override int Tier => 4;

    public override int Cost => 5500;

    public override string DisplayName => "Mega Smash";

    public override string Description =>
        "ABILITY: Launches a super-powered ping-pong ball!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var megaAttack =
            ModelExt.Duplicate<AttackModel>(
                towerModel.GetAttackModel()
            );

        megaAttack.name = "MegaSmash_Attack";
        megaAttack.range = 2000f;
        megaAttack.attackThroughWalls = true;

        var weapon = megaAttack.weapons[0];
        var projectile = weapon.projectile;

        projectile.pierce = 50f;
        projectile.GetDamageModel().damage = 50f;

        var activateAttack = new ActivateAttackModel(
            "ActivateAttackModel_MegaSmash",
            0f,
            true,
            new Il2CppReferenceArray<AttackModel>(1L),
            true,
            false,
            false,
            false,
            false,
            false
        );

        activateAttack.attacks[0] = megaAttack;

        activateAttack.AddChildDependant<AttackModel>(
            megaAttack
        );

        var ability = new AbilityHelper("MegaSmash")
        {
            DisplayName = "MEGA SMASH",

            Description =
                "Launches a super-powered ping-pong ball that deals 50 damage and can hit up to 50 Bloons!",

            AddedViaUpgrade = Id,

            Cooldown = 45f,

            Animation = 1,

            // Custom ability icon.
            IconReference = GetSpriteReference("Ability")
        };

        ability.Behaviors = new Model[]
        {
            activateAttack
        };

        TowerModelBehaviorExt.AddBehavior(
            towerModel,
            (ModelHelper)ability
        );
    }
}
