using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Works out where people can walk, from the walls and furniture, when the game
// starts. Moving furniture in the scene needs no extra step.
[DefaultExecutionOrder(-100)]
public class OfficeNavigation : MonoBehaviour
{
    [SerializeField] Transform office;
    [SerializeField] Transform[] ignore;
    [SerializeField] Bounds area = new Bounds(new Vector3(19.6f, 1f, 10.5f), new Vector3(40f, 2.6f, 21.6f));

    NavMeshDataInstance instance;

    void OnEnable()
    {
        var markups = new List<NavMeshBuildMarkup>();
        foreach (var root in ignore)
        {
            markups.Add(new NavMeshBuildMarkup { root = root, ignoreFromBuild = true });
        }
        var sources = new List<NavMeshBuildSource>();
        NavMeshBuilder.CollectSources(office, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, markups, sources);

        var settings = NavMesh.GetSettingsByIndex(0);
        settings.agentRadius = 0.24f;
        settings.agentHeight = 1.7f;
        settings.agentClimb = 0.05f;
        settings.overrideVoxelSize = true;
        settings.voxelSize = 0.06f;
        instance = NavMesh.AddNavMeshData(NavMeshBuilder.BuildNavMeshData(settings, sources, area, Vector3.zero, Quaternion.identity));
    }

    void OnDisable()
    {
        instance.Remove();
    }
}
