using UnityEngine;
using UnityEngine.Events;

namespace NekoAscend.Common
{
    /// <summary>
    /// Interruptor/boton activable por jugador o bloque empujable.
    /// </summary>
    public class SwitchTrigger : MonoBehaviour
    {
        [SerializeField] private bool isActivated;
        [SerializeField] private string playerTag = "Player";
        [SerializeField] private string pushableLayerName = "Pushable";
        [SerializeField] private UnityEvent onActivated;
        [SerializeField] private UnityEvent onDeactivated;

        public bool IsActivated => isActivated;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsValidActivator(other))
            {
                SetActivated(true);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (IsValidActivator(other))
            {
                SetActivated(false);
            }
        }

        private bool IsValidActivator(Collider2D other)
        {
            if (other.CompareTag(playerTag)) return true;
            int pushableLayer = LayerMask.NameToLayer(pushableLayerName);
            return pushableLayer >= 0 && other.gameObject.layer == pushableLayer;
        }

        private void SetActivated(bool value)
        {
            if (isActivated == value) return;
            isActivated = value;
            if (isActivated) onActivated?.Invoke();
            else onDeactivated?.Invoke();

            var sr = GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = isActivated ? Color.green : Color.yellow;
        }
    }
}
