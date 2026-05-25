using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Navigation/Back Handler")]
    public sealed class GPUIBackHandler : MonoBehaviour
    {
        [SerializeField] private GPUIModalStack modalStack;
        [SerializeField] private GPUIScreenStack screenStack;

        public bool CloseTopOrBack()
        {
            if (modalStack != null && modalStack.CloseTop())
                return true;
            if (screenStack != null)
                return screenStack.Back();
            return false;
        }
    }
}
