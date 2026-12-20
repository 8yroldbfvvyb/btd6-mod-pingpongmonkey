
using Il2CppAssets.Scripts.Unity.Display;
using UnityEngine;

namespace PingPongMonkey;

public static class GoldenBallEffect
{
    public static void Apply(UnityDisplayNode node, Color color)
    {
        var renderers = node.GetComponentsInChildren<Renderer>();

        foreach (var renderer in renderers)
        {
            if (renderer != null && renderer.material != null)
            {
                renderer.material.color = color;
            }
        }
    }
}
