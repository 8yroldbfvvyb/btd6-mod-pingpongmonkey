using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;

namespace PingPongMonkey;

public class PingPongChaos : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => MIDDLE;
    public override int Tier => 5;
    public override int Cost => 28000;
    public override string Icon => "Middle5";
    public override string Description =>
        "Fires a huge volley of balls that can hit 25 Bloons each!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();

        attack.weapons[0].projectile.pierce = 25;

        attack.weapons[0].emission =
            new ArcEmissionModel(
                "ArcEmissionModel_Chaos",
                8,
                0,
                60,
                null,
                false,
                false
            );
    }
}