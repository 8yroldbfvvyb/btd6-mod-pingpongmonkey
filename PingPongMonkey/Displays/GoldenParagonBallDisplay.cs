
using BTD_Mod_Helper.Api.Display;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Unity;
using Il2CppAssets.Scripts.Unity.Display;
using Il2CppNinjaKiwi.Common.ResourceUtils;
using UnityEngine;

namespace PingPongMonkey;

public class GoldenParagonBallDisplay : ModDisplay
{
    public override PrefabReference BaseDisplayReference =>
        Game.instance.model.GetTower(TowerType.BombShooter)
            .GetAttackModel()
            .weapons[0]
            .projectile
            .display;

    public override void ModifyDisplayNode(UnityDisplayNode node)
    {
        Set2DTexture(node, "PingPongBallDisplay");

        GoldenBallEffect.Apply(
            node,
            new Color(1f, 0.55f, 0f, 1f)
        );
    }
}
