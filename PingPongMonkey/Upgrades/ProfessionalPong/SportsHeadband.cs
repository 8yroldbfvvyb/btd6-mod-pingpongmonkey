using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;

namespace PingPongMonkey;

public class SportsHeadband : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => BOTTOM;
    public override int Tier => 1;
    public override int Cost => 200;
    public override string Icon => "Bottom1";
    public override string Description =>
        "The monkey can see Bloons from farther away!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();

        towerModel.range *= 1.15f;
        attack.range *= 1.15f;
    }
}