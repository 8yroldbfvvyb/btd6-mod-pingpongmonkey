
using BTD_Mod_Helper.Api.Display;
using Il2CppAssets.Scripts.Unity.Display;
using MelonLoader;
using UnityEngine;

namespace PingPongMonkey;

public class SportsHeadbandTowerDisplay : PingPongMonkeyDisplay
{
    public override bool UseForTower(int[] tiers)
    {
        return tiers.Length == 3 && tiers[2] >= 1;
    }

    public override void ModifyDisplayNode(UnityDisplayNode node)
    {
        // Preserve the working blue paddle.
        base.ModifyDisplayNode(node);

        MelonLogger.Msg(
            "[PPM] Inspecting Triple Shot display..."
        );

        // Get the actual Dart Monkey 0-3-0 display.
        string tripleShotGuid = GetDisplay(
            "DartMonkey",
            0,
            2,
            0
        );

        MelonLogger.Msg(
            "[PPM] Triple Shot GUID: " + tripleShotGuid
        );

        // Load and inspect the Triple Shot display.
        UseNode(tripleShotGuid, tripleShotNode =>
        {
            MelonLogger.Msg(
                "[PPM] ===== TRIPLE SHOT HIERARCHY ====="
            );

            tripleShotNode.PrintInfo();

            MelonLogger.Msg(
                "[PPM] ===== END HIERARCHY ====="
            );
        });

        MelonLogger.Msg(
            "[PPM] Display inspection requested!"
        );
    }
}
