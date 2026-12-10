using UnityEngine;

namespace NekoAscend.Common
{
    /// <summary>
    /// Marca un objeto como peligroso. Mata al jugador al tocarlo.
    /// </summary>
    public class Hazard : MonoBehaviour
    {
        [SerializeField] private bool instantKill = true;

        public bool InstantKill => instantKill;
    }
}
