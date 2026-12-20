using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;

namespace PingPongMonkey;

public class DoublePaddle : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => MIDDLE;
    public override int Tier => 2;
    public override int Cost => 650;
    public override string Icon => "Middle2";
    public override string Description =>
        "The monkey fires two ping-pong balls!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();

        attack.weapons[0].emission =
            new ArcEmissionModel(
                "ArcEmissionModel_",
                2,
                0,
                20,
                null,
                false,
                false
            );
    }
}