using UnityEngine;

// Old moving obstacle: walks between pointA and pointB.
public class PatrolEnemy : MonoBehaviour
{
    const float ARRIVE_DISTANCE = 0.1f;

    public Transform pointA;
    public Transform pointB;
    public bool faceDirection = false;

    Transform target;

    void Start() => target = pointB;

    void Update()
    {
        if (pointA == null || pointB == null) return;

        float step = GameConfig.Instance.items.movingObstacleSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, target.position, step);

        Vector3 look = new Vector3(target.position.x, transform.position.y, target.position.z);
        if (faceDirection && (look - transform.position).sqrMagnitude > 0.001f)
            transform.LookAt(look);

        if (Vector3.Distance(transform.position, target.position) < ARRIVE_DISTANCE)
            target = target == pointA ? pointB : pointA;
    }
}
