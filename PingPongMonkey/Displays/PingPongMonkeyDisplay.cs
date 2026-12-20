
using System.Collections.Generic;

using BTD_Mod_Helper.Api.Display;
using BTD_Mod_Helper.Api.Towers;

using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Unity;
using Il2CppAssets.Scripts.Unity.Display;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

using MelonLoader;
using UnityEngine;

namespace PingPongMonkey;

public class PingPongMonkeyDisplay : ModTowerDisplay<PingPongMonkeyTower>
{
    public override string BaseDisplay =>
        Game.instance.model.GetTower(TowerType.DartMonkey)
            .display.guidRef;

    public override bool UseForTower(int[] tiers)
    {
        return tiers.Length == 3 && tiers[2] == 0;
    }

    public override bool ModifiesUnityObject => true;

    public override void ModifyDisplayNode(UnityDisplayNode node)
    {
        MelonLogger.Msg("[PPM] Starting paddle conversion!");

        var dart = FindDescendant(node.transform, "DartMonkeyDart");

        if (dart == null)
        {
            MelonLogger.Error("[PPM] Dart mesh not found!");
            return;
        }

        var meshFilter = dart.GetComponent<MeshFilter>();
        var meshRenderer = dart.GetComponent<MeshRenderer>();

        if (meshFilter == null || meshRenderer == null)
        {
            MelonLogger.Error("[PPM] Mesh components missing!");
            return;
        }

        meshFilter.sharedMesh = CreatePaddleMesh();

        dart.name = "PingPongPaddle";
        dart.gameObject.SetActive(true);
        meshRenderer.enabled = true;
        dart.localScale = Vector3.one * 0.05f;

        var blueTexture = new Texture2D(
            2, 2, TextureFormat.RGBA32, false
        );

        Color blue = new Color(0.03f, 0.28f, 1f, 1f);

        blueTexture.SetPixel(0, 0, blue);
        blueTexture.SetPixel(1, 0, blue);
        blueTexture.SetPixel(0, 1, blue);
        blueTexture.SetPixel(1, 1, blue);

        blueTexture.Apply();

        var material = meshRenderer.material;
        material.mainTexture = blueTexture;
        material.color = Color.white;

        node.RecalculateGenericRenderers();

        MelonLogger.Msg("[PPM] Paddle mesh assigned!");
        MelonLogger.Msg("[PPM] Paddle color: BLUE");

        node.PrintInfo();
    }

    private static Transform? FindDescendant(
        Transform parent,
        string targetName)
    {
        if (parent.name == targetName)
            return parent;

        for (int i = 0; i < parent.childCount; i++)
        {
            var result = FindDescendant(
                parent.GetChild(i),
                targetName
            );

            if (result != null)
                return result;
        }

        return null;
    }

    private static Mesh CreatePaddleMesh()
    {
        var vertices = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();

        const int segments = 48;
        const float radius = 0.35f;
        const float centerY = 0.18f;
        const float depth = 0.035f;

        int frontCenter = vertices.Count;
        vertices.Add(new Vector3(0f, centerY, depth));
        uvs.Add(new Vector2(0.5f, 0.5f));

        int frontRing = vertices.Count;

        for (int i = 0; i < segments; i++)
        {
            float angle = 2f * Mathf.PI * i / segments;
            float x = Mathf.Cos(angle) * radius;
            float y = centerY + Mathf.Sin(angle) * radius;

            vertices.Add(new Vector3(x, y, depth));
            uvs.Add(new Vector2(0.5f + x, 0.5f + y));
        }

        int backCenter = vertices.Count;
        vertices.Add(new Vector3(0f, centerY, -depth));
        uvs.Add(new Vector2(0.5f, 0.5f));

        int backRing = vertices.Count;

        for (int i = 0; i < segments; i++)
        {
            float angle = 2f * Mathf.PI * i / segments;
            float x = Mathf.Cos(angle) * radius;
            float y = centerY + Mathf.Sin(angle) * radius;

            vertices.Add(new Vector3(x, y, -depth));
            uvs.Add(new Vector2(0.5f + x, 0.5f + y));
        }

        for (int i = 0; i < segments; i++)
        {
            int next = (i + 1) % segments;

            triangles.Add(frontCenter);
            triangles.Add(frontRing + i);
            triangles.Add(frontRing + next);

            triangles.Add(backCenter);
            triangles.Add(backRing + next);
            triangles.Add(backRing + i);

            triangles.Add(frontRing + i);
            triangles.Add(backRing + i);
            triangles.Add(backRing + next);

            triangles.Add(frontRing + i);
            triangles.Add(backRing + next);
            triangles.Add(frontRing + next);
        }

        AddBox(vertices, uvs, triangles, 0.10f, -0.48f, -0.08f, depth);

        var vertexArray = new Il2CppStructArray<Vector3>(vertices.Count);
        var uvArray = new Il2CppStructArray<Vector2>(uvs.Count);
        var triangleArray = new Il2CppStructArray<int>(triangles.Count);

        for (int i = 0; i < vertices.Count; i++)
            vertexArray[i] = vertices[i];

        for (int i = 0; i < uvs.Count; i++)
            uvArray[i] = uvs[i];

        for (int i = 0; i < triangles.Count; i++)
            triangleArray[i] = triangles[i];

        var mesh = new Mesh();
        mesh.name = "PingPongPaddleMesh";
        mesh.vertices = vertexArray;
        mesh.uv = uvArray;
        mesh.triangles = triangleArray;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

    private static void AddBox(
        List<Vector3> vertices,
        List<Vector2> uvs,
        List<int> triangles,
        float width,
        float bottom,
        float top,
        float depth)
    {
        int start = vertices.Count;
        float halfWidth = width / 2f;

        vertices.Add(new Vector3(-halfWidth, bottom, depth));
        vertices.Add(new Vector3(halfWidth, bottom, depth));
        vertices.Add(new Vector3(halfWidth, top, depth));
        vertices.Add(new Vector3(-halfWidth, top, depth));

        vertices.Add(new Vector3(-halfWidth, bottom, -depth));
        vertices.Add(new Vector3(halfWidth, bottom, -depth));
        vertices.Add(new Vector3(halfWidth, top, -depth));
        vertices.Add(new Vector3(-halfWidth, top, -depth));

        for (int i = 0; i < 8; i++)
            uvs.Add(new Vector2(0.5f, 0.5f));

        int[] faces =
        {
            0, 1, 2, 0, 2, 3,
            4, 6, 5, 4, 7, 6,
            0, 3, 7, 0, 7, 4,
            1, 5, 6, 1, 6, 2,
            0, 4, 5, 0, 5, 1,
            3, 2, 6, 3, 6, 7
        };

        foreach (int index in faces)
            triangles.Add(start + index);
    }
}
