using UnityEngine;
using UnityEngine.UI;
using NekoAscend.Player;

namespace NekoAscend.UI
{
    /// <summary>
    /// Muestra la energia de agarre (wall cling) en una barra de UI.
    /// </summary>
    public class ClingStaminaUI : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private Image fillImage;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Comportamiento")]
        [SerializeField] private bool hideWhenFull = true;
        [SerializeField] private float visibleAlpha = 1f;
        [SerializeField] private float hiddenAlpha = 0f;

        private void Awake()
        {
            if (playerMovement == null)
            {
                playerMovement = FindFirstObjectByType<PlayerMovement>();
            }
        }

        private void Update()
        {
            if (playerMovement == null || fillImage == null)
            {
                return;
            }

            float normalized = Mathf.Clamp01(playerMovement.ClingStaminaNormalized);
            fillImage.fillAmount = normalized;

            if (canvasGroup != null)
            {
                bool shouldShow = !hideWhenFull || normalized < 0.999f;
                canvasGroup.alpha = shouldShow ? visibleAlpha : hiddenAlpha;
            }
        }
    }
}
