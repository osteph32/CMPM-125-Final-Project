using UnityEngine;

namespace ScrapEscape.RiverBlockout
{
    public class BlockoutButton : MonoBehaviour
    {
        public Rigidbody scrap;
        public BlockoutMover mechanism;
        public Renderer indicator;
        public bool needsThrow;
        public BlockoutProgress progress;
        public int checkpoint = -1;

        [Header("Clean Room")]
        public TrashRoom room;   // leave empty if this button has no cleanup requirement
        public Color blockedColor = new Color(1f, 0.5f, 0f);

        private bool activated;

        private void OnTriggerStay(Collider other)
        {
            if (!needsThrow && other.attachedRigidbody == scrap) TryActivate();
        }

        private void OnCollisionEnter(Collision hit)
        {
            if (needsThrow && hit.rigidbody == scrap && scrap.GetComponent<ThrownObject>() != null
                && hit.relativeVelocity.magnitude >= 2f) TryActivate();
        }

        private void TryActivate()
        {
            if (activated) return;

            if (room != null && !room.isClean)
            {
                indicator.material.color = blockedColor;
                return;
            }

            activated = true;
            indicator.material.color = Color.green;
            mechanism.Activate();
            if (progress != null && checkpoint >= 0) progress.ReachCheckpoint(checkpoint);
        }
    }
}