using UnityEngine;

namespace QZ3
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class EnemyController : MonoBehaviour
    {
        [Min(0f)] public float speed = 3f;
        [Min(0f)] public float patrolDistance = 10f;

        private Rigidbody body;
        private Vector3 leftPoint;
        private Vector3 rightPoint;
        private bool movingRight = true;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            Vector3 offset = Vector3.right * patrolDistance;
            leftPoint = body.position - offset;
            rightPoint = body.position + offset;
        }

        private void FixedUpdate()
        {
            Vector3 target = movingRight ? rightPoint : leftPoint;
            Vector3 nextPosition = Vector3.MoveTowards(
                body.position, target, speed * Time.fixedDeltaTime);
            body.MovePosition(nextPosition);

            if (nextPosition.Equals(target))
            {
                movingRight = !movingRight;
            }
        }
    }
}
