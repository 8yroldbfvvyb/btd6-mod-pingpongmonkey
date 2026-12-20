using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;

namespace PingPongMonkey;

public class PinballMonkey : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => MIDDLE;
    public override int Tier => 4;
    public override int Cost => 7200;
    public override string Icon => "Middle4";
    public override string Description =>
        "Each ping-pong ball can hit up to 10 Bloons!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();

        attack.weapons[0].projectile.pierce = 10;
    }
}