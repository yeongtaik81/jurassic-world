using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DinoFrontierRanch.Runtime
{
    public sealed class MapViewportInput : MonoBehaviour, IScrollHandler
    {
        private Action<float> scrollHandler;

        public void Initialize(Action<float> onScroll)
        {
            scrollHandler = onScroll;
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (scrollHandler == null)
            {
                return;
            }

            float delta = eventData.scrollDelta.y;
            if (Mathf.Abs(delta) < 0.01f)
            {
                return;
            }

            scrollHandler(delta);
            eventData.Use();
        }
    }
}
