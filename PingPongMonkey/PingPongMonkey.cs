
global using BTD_Mod_Helper.Extensions;

using MelonLoader;
using BTD_Mod_Helper;
using PingPongMonkey;

[assembly: MelonInfo(typeof(PingPongMonkey.PingPongMonkey), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6-Epic")]

namespace PingPongMonkey;

public class PingPongMonkey : BloonsTD6Mod
{
    public override void OnApplicationStart()
    {
        ModHelper.Msg<PingPongMonkey>(
            "Replenished the Ping Pong balls!"
        );

        MelonLogger.Msg(
            "[PPM] Mod started successfully!"
        );
    }
}
