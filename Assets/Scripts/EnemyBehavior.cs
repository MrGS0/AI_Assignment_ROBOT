using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyController))]
public class EnemyBehavior : MonoBehaviour
{
    EnemyController controller;

    private void Awake()
    {
        controller = GetComponent<EnemyController>();
    }

    private void Start()
    {
        controller.InitializeController();
    }

    private void Update()
    {
        controller.UpdateController();

        if (HasArrived()) WalkTo(controller.GetPosition(ThirdPersonMovement.playerPosition));
    }

    bool HasArrived()
    {
        if (controller.moveBuffer.Count > 0) return false;

        Vector2Int tile = controller.GetPosition(transform.position);
        Vector3 tilePosition = controller.map[tile].tile.tile_object.transform.position;
        return Vector3.Distance(transform.position, tilePosition) < 0.05f;
    }

    void WalkTo(Vector2Int goal)
    {
        Vector2Int start = controller.GetPosition(transform.position);
        List<Vector2Int> path = GridPathFinder.FindPathBFS(controller, start, goal);

        // Stanna en ruta före spelaren
        if (path.Count > 0) path.RemoveAt(path.Count - 1);

        controller.SetMoveBuffer(path);
    }
}