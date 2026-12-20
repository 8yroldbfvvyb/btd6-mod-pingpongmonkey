
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;

namespace PingPongMonkey;

public class SuperSpin : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => TOP;

    public override int Tier => 2;
    public override string Icon => "Top2";
    public override int Cost => 400;

    public override string Description =>
        "The monkey spins its paddle 20% faster!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();

        attack.weapons[0].Rate *= 0.8f;
    }
}
