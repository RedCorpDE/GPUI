using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Modal Window")]
    public sealed class GPUIModalWindow : GPUIWindow
    {
        [SerializeField] private bool closeWhenBackdropClicked = true;

        public bool CloseWhenBackdropClicked
        {
            get => closeWhenBackdropClicked;
            set => closeWhenBackdropClicked = value;
        }
    }
}
