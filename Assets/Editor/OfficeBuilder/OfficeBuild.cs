using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Office > Rebuild Office makes every piece again and lays out the whole scene.
// Changes made by hand in the Office scene are replaced, so edit the builder
// scripts for anything you want to keep.
public static class OfficeBuild
{
    public const string ScenePath = "Assets/Scenes/Office.unity";

    [MenuItem("Office/Rebuild Office")]
    public static void Rebuild()
    {
        Pieces();
        Scene();
        Lightmapping.BakeAsync();
    }

    public static void Pieces()
    {
        Directory.CreateDirectory("Assets/Office");
        Mats.Build();
        Imported.Build();
        Furniture.Build();
        Fixtures.Build();
        Sounds.Build();
        MoreSounds.Build();
        DeskSounds.Build();
        SocialSounds.Build();
        RoomSounds.Build();
        FridgeBuilder.Build();
        FruitBuilder.Build();
        Staff.Build(Life.PeopleLayer());
        AssetDatabase.SaveAssets();
    }

    // Only the people. The scene and its baked light stay as they are.
    public static void People()
    {
        Mats.Build();
        Imported.People();
        Staff.Build(Life.PeopleLayer());
        AssetDatabase.SaveAssets();
    }

    public static void Scene()
    {
        Mats.Build();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var office = new GameObject("Office").transform;
        Building.Build(Child(office, "Building"));
        Building.City(Child(office, "City"));
        Rooms.Build(Child(office, "Rooms"));
        Decor.Build(Child(office, "Decor"));
        Details.Build(Child(office, "Details"));
        Lighting.Build(Child(office, "Lighting"));
        Life.Build(office);
        AmbienceBuilder.Build(office);
        CheckShapes();
        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    // A piece without its shape cannot be seen or stood on, so stop instead of saving it.
    static void CheckShapes()
    {
        foreach (var filter in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include))
        {
            if (filter.sharedMesh == null)
            {
                throw new System.InvalidOperationException($"{filter.name} has no shape. Run Office > Rebuild Office again.");
            }
        }
    }

    static Transform Child(Transform parent, string name)
    {
        var child = new GameObject(name).transform;
        child.SetParent(parent, false);
        return child;
    }
}
