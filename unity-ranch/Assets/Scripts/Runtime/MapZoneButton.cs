using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DinoFrontierRanch.Runtime
{
    public sealed class MapZoneButton : MonoBehaviour,
        IInitializePotentialDragHandler,
        IPointerDownHandler,
        IBeginDragHandler,
        IDragHandler,
        IEndDragHandler,
        IPointerClickHandler
    {
        private ScrollRect scrollRect;
        private Action<string> clickHandler;
        private string sectionId;
        private bool dragged;

        public void Initialize(ScrollRect targetScrollRect, string targetSectionId, Action<string> onClick)
        {
            scrollRect = targetScrollRect;
            sectionId = targetSectionId;
            clickHandler = onClick;
        }

        public void OnInitializePotentialDrag(PointerEventData eventData)
        {
            if (scrollRect != null)
            {
                scrollRect.OnInitializePotentialDrag(eventData);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            dragged = false;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            dragged = true;
            if (scrollRect != null)
            {
                scrollRect.OnBeginDrag(eventData);
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (scrollRect != null)
            {
                scrollRect.OnDrag(eventData);
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (scrollRect != null)
            {
                scrollRect.OnEndDrag(eventData);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (dragged || clickHandler == null)
            {
                return;
            }

            clickHandler(sectionId);
        }
    }
}
