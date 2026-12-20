using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.TowerSets;

namespace PingPongMonkey;

public class PingPongMonkeyTower : ModTower
{
    public override string Name => "Ping Pong Monkey";

    public override TowerSet TowerSet => TowerSet.Primary;
    public override string Portrait => "InShopIcon";
    public override string BaseTower => TowerType.DartMonkey;
    public override string Icon => "InShopIcon";
    public override int Cost => 450;

    public override int TopPathUpgrades => 5;
    public override int MiddlePathUpgrades => 5;
    public override int BottomPathUpgrades => 5;

    public override string Description =>
        "A monkey who traded darts for ping-pong paddles!";

    public override ParagonMode ParagonMode =>
        ParagonMode.Base555;

    public override bool IsValidCrosspath(params int[] tiers)
    {
        return tiers.Length == 3
            && tiers[0] >= 0 && tiers[0] <= TopPathUpgrades
            && tiers[1] >= 0 && tiers[1] <= MiddlePathUpgrades
            && tiers[2] >= 0 && tiers[2] <= BottomPathUpgrades;
    }

    public override void ModifyBaseTowerModel(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();

        var projectile = attack.weapons[0].projectile;

        // Replace the Dart Monkey projectile display.
        projectile.ApplyDisplay<PingPongBallDisplay>();
    }
}