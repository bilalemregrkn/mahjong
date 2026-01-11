using UnityEngine;

namespace MyStone
{
    public sealed class RayGun : MonoBehaviour
    {
        [Min(0f)] [SerializeField] private float distance = 10f;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

        [Header("Gizmo")] [SerializeField] private bool drawGizmo = true;

        private Vector3 LocalDirection => transform.forward;

        /// <summary>
        /// Casts from origin in the given world direction and distance.
        /// Returns true if hit, and outputs hit transform + hit info.
        /// </summary>
        public bool TryFire(Vector3 origin, Vector3 worldDirection, float maxDistance, out Transform hitTransform,
            out RaycastHit hit)
        {
            hitTransform = null;
            hit = default;

            if (maxDistance <= 0f)
                return false;

            if (worldDirection.sqrMagnitude < 0.000001f)
                return false;

            worldDirection.Normalize();

            if (Physics.Raycast(origin, worldDirection, out hit, maxDistance, hitMask, triggerInteraction))
            {
                hitTransform = hit.transform;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Casts using this component's settings:
        /// origin = transform.position
        /// direction = transform.TransformDirection(localDirection)
        /// distance = distance
        /// </summary>
        public bool TryFire(out Transform hitTransform)
        {
            var origin = transform.position;
            var dir = LocalDirection;

            return TryFire(origin, dir, distance, out hitTransform, out _);
        }


        private void OnDrawGizmos()
        {
            if (!drawGizmo)
                return;

            var origin = transform.position;

            var dir = LocalDirection;
            if (dir.sqrMagnitude < 0.000001f)
                return;

            dir.Normalize();

            var maxDist = Mathf.Max(0f, distance);

            // Draw full ray (default)
            Gizmos.color = Color.gray;
            Gizmos.DrawLine(origin, origin + dir * maxDist);

            // Draw hit segment + hit point (if any)
            if (Physics.Raycast(origin, dir, out var hit, maxDist, hitMask, triggerInteraction))
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(origin, hit.point);

                Gizmos.color = Color.yellow;
                Gizmos.DrawSphere(hit.point, 0.05f);
            }
            else
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(origin + dir * maxDist, 0.04f);
            }
        }
    }
}