using UnityEngine;

namespace Poxynam
{
    public class Goal : MonoBehaviour
    {
        [SerializeField]
        private int _requiredNumber;

        private BoxCollider _bc;

        private void Awake()
        {
            if (_bc == null)
            {
                _bc = GetComponent<BoxCollider>();
            }
        }
    }
}
