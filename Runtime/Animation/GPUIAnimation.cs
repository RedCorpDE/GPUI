using System.Collections;
using UnityEngine;

namespace RedCorp.GPUI
{
    public abstract class GPUIAnimation : MonoBehaviour
    {
        [Min(0f)] public float duration = 0.15f;

        public void Play()
        {
            StopAllCoroutines();
            StartCoroutine(PlayRoutine());
        }

        protected abstract IEnumerator PlayRoutine();
    }
}
