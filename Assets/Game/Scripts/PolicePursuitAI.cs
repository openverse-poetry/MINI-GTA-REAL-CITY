using UnityEngine;

namespace MiniGTA {
    /// <summary>Simple prototype police pursuer. Spawn/assign a target and wanted system to enable pursuit.</summary>
    public class PolicePursuitAI : MonoBehaviour {
        public Transform target;
        public WantedSystem wanted;
        public float patrolSpeed=5f;
        public float chaseSpeed=10f;
        public float arrestDistance=2.2f;
        public float despawnDistance=180f;
        public bool IsChasing { get { return wanted && wanted.Stars > 0 && target; } }

        void Update() {
            if (!target || !wanted || wanted.Stars <= 0) return;
            Vector3 delta=target.position-transform.position; delta.y=0;
            float distance=delta.magnitude;
            if (distance > despawnDistance) return;
            if (distance > .1f) {
                transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(delta),Time.deltaTime*3f);
                transform.position += transform.forward * chaseSpeed * Time.deltaTime;
            }
            if (distance <= arrestDistance) {
                wanted.Arrested();
                target.position += Vector3.up * .1f;
            }
        }
    }
}