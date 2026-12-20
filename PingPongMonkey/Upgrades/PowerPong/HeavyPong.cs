using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;

namespace PingPongMonkey;

public class HeavyPong : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => TOP;
    public override int Tier => 3;
    public override int Cost => 1600;
    public override string Icon => "Top3";
    public override string Description =>
        "Heavy balls deal extra damage and hit harder!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        attack.weapons[0].projectile.GetDamageModel().damage += 2;
    }
}