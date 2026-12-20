using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;

namespace PingPongMonkey;

public class QuickReflexes : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => BOTTOM;
    public override int Tier => 2;
    public override int Cost => 500;
    public override string Icon => "Bottom2";
    public override string Description =>
        "The monkey reacts 20% faster!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();

        attack.weapons[0].Rate *= 0.8f;
    }
}