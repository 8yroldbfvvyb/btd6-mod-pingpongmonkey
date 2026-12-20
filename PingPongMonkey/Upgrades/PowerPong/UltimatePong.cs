using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;

namespace PingPongMonkey;

public class UltimatePong : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => TOP;
    public override int Tier => 5;
    public override int Cost => 32000;
    public override string Icon => "Top5";
    public override string Description =>
        "The ultimate ping-pong weapon!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        attack.weapons[0].projectile.GetDamageModel().damage += 10;
        attack.weapons[0].Rate *= 0.7f;
    }
}