using UnityEngine;

namespace NekoAscend.Environment
{
    /// <summary>
    /// Configura el comportamiento de una superficie adherente (tela/esponja).
    /// </summary>
    public class WallSurface : MonoBehaviour
    {
        [Header("Comportamiento")]
        [Tooltip("Si es true, Nova puede adherirse (wall cling) a esta pared.")]
        public bool clingable = true;

        [Tooltip("Multiplicador de gasto de energia al adherirse (tela = mas, esponja = menos).")]
        public float staminaDrainMultiplier = 1f;

        [Tooltip("Multiplicador de velocidad al trepar/bajar en esta superficie.")]
        public float climbSpeedMultiplier = 1f;

        [Tooltip("Si es true, el salto de pared desde esta superficie es mas fuerte (opcional).")]
        public bool isBouncy = false;

        [Tooltip("Multiplicador de impulso de wall jump cuando es bouncy.")]
        public float wallJumpBoostMultiplier = 1.2f;
    }
}
