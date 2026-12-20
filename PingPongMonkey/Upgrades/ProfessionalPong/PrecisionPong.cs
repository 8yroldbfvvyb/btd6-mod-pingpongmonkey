using System;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2Cpp;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Filters;

namespace PingPongMonkey;

public class PrecisionPong : ModUpgrade<PingPongMonkeyTower>
{
    public override int Path => BOTTOM;
    public override int Tier => 3;
    public override int Cost => 1800;
    public override string Icon => "Bottom3";
    public override string Description =>
        "The monkey can detect and attack Camo Bloons!";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        Il2CppGenericIEnumerable.ForEach<FilterInvisibleModel>(
            towerModel.GetDescendants<FilterInvisibleModel>(),
            (Action<FilterInvisibleModel>)(filter =>
            {
                filter.isActive = false;
            })
        );
    }
}