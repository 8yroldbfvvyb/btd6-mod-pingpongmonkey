
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;

namespace PingPongMonkey;

public class HardPaddle : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => TOP;
    public override int Tier => 1;
    public override int Cost => 250;
    public override string Icon => "Top1";
    public override string Description =>
        "A stronger paddle deals extra damage!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        attack.weapons[0].projectile.GetDamageModel().damage += 1;
    }
}
