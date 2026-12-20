using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;

namespace PingPongMonkey;

public class ExtraBounce : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => MIDDLE;
    public override int Tier => 1;
    public override int Cost => 300;
    public override string Icon => "Middle1";
    public override string Description =>
        "Ping-pong balls bounce 2 extra times!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        attack.weapons[0].projectile.pierce += 2;
    }
}