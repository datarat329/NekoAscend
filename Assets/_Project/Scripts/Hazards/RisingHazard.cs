using UnityEngine;

namespace NekoAscend.Hazards
{
    /// <summary>
    /// Peligro que sube constantemente (plasma/lava del nivel 4).
    /// </summary>
    public class RisingHazard : MonoBehaviour
    {
        [SerializeField] private float riseSpeed = 1.5f;
        [SerializeField] private bool isRising = true;
        [SerializeField] private float maxHeight = 999f;

        private void Update()
        {
            if (!isRising) return;
            if (transform.position.y >= maxHeight) return;

            transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        }

        public void StartRising() => isRising = true;
        public void StopRising() => isRising = false;
        public void SetRiseSpeed(float speed) => riseSpeed = speed;
    }
}
