using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DesafioDoMilhao
{
    public sealed class TouchHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public Action<bool> HeldChanged;
        public void OnPointerDown(PointerEventData eventData) => HeldChanged?.Invoke(true);
        public void OnPointerUp(PointerEventData eventData) => HeldChanged?.Invoke(false);
        public void OnPointerExit(PointerEventData eventData) => HeldChanged?.Invoke(false);
        private void OnDisable() => HeldChanged?.Invoke(false);
    }
}
