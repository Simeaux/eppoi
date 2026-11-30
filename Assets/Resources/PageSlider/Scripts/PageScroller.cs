#region Includes
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#endregion

namespace TS.PageSlider
{
    /// <summary>
    /// The PageScroller class manages scrolling within a PageSlider component. 
    /// It handles user interaction for swiping between pages and snapping to the closest page on release.
    /// </summary>
    public class PageScroller : MonoBehaviour, IBeginDragHandler, IEndDragHandler
    {
        #region Variables

        [Header("Configuration")]

        /// <summary>
        /// Minimum delta drag required to consider a page change (normalized value between 0 and 1).
        /// </summary>
        [Tooltip("Minimum delta drag required to consider a page change (normalized value between 0 and 1)")]
        [SerializeField] private float _minDeltaDrag = 0.1f;

        /// <summary>
        /// Duration (in seconds) for the page snapping animation.
        /// </summary>
        [Tooltip("Duration (in seconds) for the page snapping animation")]
        [SerializeField] private float _snapDuration = 0.3f;

        [Header("Events")]

        /// <summary>
        /// Event triggered when a page change starts. 
        /// The event arguments are the index of the current page and the index of the target page.
        /// </summary>
        [Tooltip("Event triggered when a page change starts: index current page, index of target page")]
        public UnityEvent<int, int> OnPageChangeStarted;

        /// <summary>
        /// Event triggered when a page change ends. 
        /// The event arguments are the index of the current page and the index of the new active page.
        /// </summary>
        [Tooltip("Event triggered when a page change ends: index of the current page, index of the new active page")]
        public UnityEvent<int, int> OnPageChangeEnded;

        /// <summary>
        /// Gets the rectangle of the ScrollRect component used for scrolling.
        /// </summary>
        public Rect Rect
        {
            get
            {
#if UNITY_EDITOR
                if (_scrollRect == null)
                {
                    _scrollRect = FindScrollRect();
                }
#endif
                return ((RectTransform)_scrollRect.transform).rect;
            }
        }

        /// <summary>
        /// Gets the RectTransform of the content being scrolled within the ScrollRect.
        /// </summary>
        public RectTransform Content
        {
            get
            {
#if UNITY_EDITOR
                if (_scrollRect == null)
                {
                    _scrollRect = FindScrollRect();
                }
#endif
                return _scrollRect.content;
            }
        }

        private ScrollRect _scrollRect;

        private int _currentPage; // Index of the currently active page.
        private int _targetPage; // Index of the target page during a page change animation.

        private float _startNormalizedPosition; // Normalized position of the scroll bar when drag begins.
        private float _targetNormalizedPosition; // Normalized position of the scroll bar for the target page.
        private float _moveSpeed; // Speed of the scroll bar animation (normalized units per second).

        #endregion

        private void Awake()
        {
            _scrollRect = FindScrollRect();
        }
        private void Update()
        {
            // If there's no movement in progress (moveSpeed is 0), exit the function early.
            if (_moveSpeed == 0) { return; }

            // Get the current normalized position of the scroll rect (between 0 and 1).
            // Update the current position based on the move speed and deltaTime.
            var position = _scrollRect.horizontalNormalizedPosition;
            position += _moveSpeed * Time.deltaTime;

            // Determine the minimum and maximum allowed positions based on the move direction:
            //  - If moving forward (positive moveSpeed): current position is the minimum, target position is the maximum.
            //  - If moving backward (negative moveSpeed): current position is the maximum, target position is the minimum.
            // Clamp the current position to stay within the valid range (between min and max).
            var min = _moveSpeed > 0 ? position : _targetNormalizedPosition;
            var max = _moveSpeed > 0 ? _targetNormalizedPosition : position;
            position = Mathf.Clamp(position, min, max);

            // Update the actual position of the scroll rect in the ScrollRect component.
            _scrollRect.horizontalNormalizedPosition = position;

            // Check if the scroll rect has reached the target position (within a small tolerance using Mathf.Epsilon).
            if (Mathf.Abs(_targetNormalizedPosition - position) < Mathf.Epsilon)
            {
                // Stop the movement by setting moveSpeed to 0.
                _moveSpeed = 0;

                // Invoke the OnPageChangeEnded event to signal the completion of the page change animation.
                // The event arguments are the index of the previous page and the index of the new active page.
                OnPageChangeEnded?.Invoke(_currentPage, _targetPage);

                // Update the _currentPage variable to reflect the new active page.
                _currentPage = _targetPage;
            }
        }

        public void SetPage(int index)
        {
            _scrollRect.horizontalNormalizedPosition = GetTargetPagePosition(index);

            _targetPage = index;
            _currentPage = index;
            OnPageChangeEnded?.Invoke(0, _currentPage);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            // Store the starting normalized position of the scroll bar.
            _startNormalizedPosition = _scrollRect.horizontalNormalizedPosition;

            // Check if the target page is different from the current page.
            if (_targetPage != _currentPage)
            {
                // If they are different, it means we were potentially in the middle of an animation
                // for a previous page change that got interrupted by this drag. 
                // Therefore, signal the end of the previous page change animation (if any)
                // by invoking the OnPageChangeEnded event.
                // The event arguments are the index of the previous page (_currentPage) 
                // and the index of the target page (_targetPage).
                OnPageChangeEnded?.Invoke(_currentPage, _targetPage);

                // Update the _currentPage variable to reflect the target page,
                // as this is now the intended page after the drag begins.
                _currentPage = _targetPage;
            }

            // Reset the move speed to 0 to stop any ongoing scroll animations.
            // This is necessary because a drag interaction might interrupt an ongoing page change animation.
            _moveSpeed = 0;
        }
        public void OnEndDrag(PointerEventData eventData)
        {
            if (_scrollRect == null || _scrollRect.content == null)
                return;

            Canvas.ForceUpdateCanvases();

            int lastPage = GetPageCount();

            // Nessuna pagina o una sola pagina: non c'è nulla da scorrere.
            if (lastPage <= 0)
            {
                _currentPage = 0;
                _targetPage = 0;
                _moveSpeed = 0;
                return;
            }

            float pageWidth = 1f / lastPage;
            float pagePosition = _currentPage * pageWidth;

            float currentPosition = _scrollRect.horizontalNormalizedPosition;
            float minPageDrag = pageWidth * _minDeltaDrag;

            bool isForwardDrag = currentPosition > _startNormalizedPosition;

            float switchPageBreakpoint =
                pagePosition + (isForwardDrag ? minPageDrag : -minPageDrag);

            int page = _currentPage;

            if (isForwardDrag && currentPosition > switchPageBreakpoint)
            {
                page++;
            }
            else if (!isForwardDrag && currentPosition < switchPageBreakpoint)
            {
                page--;
            }

            // Impedisce di superare la prima o l'ultima pagina.
            page = Mathf.Clamp(page, 0, lastPage);

            ScrollToPage(page);
        }
        /// <summary>
        /// This function handles initiating a page change animation based on a target page index 
        /// during a scroll interaction. It calculates the target scroll position, determines if a page change 
        /// is required based on drag distance and direction, and triggers the animation if necessary.
        /// </summary>
        /// <param name="page">The index of the target page to scroll to.</param>
        private void ScrollToPage(int page)
        {
            if (_scrollRect == null || _scrollRect.content == null)
                return;

            int lastPage = GetPageCount();

            page = Mathf.Clamp(page, 0, lastPage);

            _targetNormalizedPosition = GetTargetPagePosition(page);

            _moveSpeed = 0;

            _targetPage = page;

            if (_targetPage == _currentPage)
            {
                _scrollRect.horizontalNormalizedPosition = _targetNormalizedPosition;
                return;
            }

            _moveSpeed =
                (_targetNormalizedPosition - _scrollRect.horizontalNormalizedPosition)
                / Mathf.Max(_snapDuration, 0.01f);

            OnPageChangeStarted?.Invoke(_currentPage, _targetPage);
        }
        /// <summary>
        /// Calculates the number of scrollable pages in the scroll view, considering the content and viewport width.
        /// </summary>
        /// <returns>The number of scrollable pages.</returns>
        private int GetPageCount()
        {
            if (_scrollRect == null || _scrollRect.content == null)
                return 0;

            float contentWidth = _scrollRect.content.rect.width;
            float viewportWidth = _scrollRect.viewport != null
                ? _scrollRect.viewport.rect.width
                : ((RectTransform)_scrollRect.transform).rect.width;

            if (viewportWidth <= 0 || contentWidth <= 0)
                return 0;

            // Restituisce l'indice dell'ultima pagina, non il numero totale.
            return Mathf.Max(
                0,
                Mathf.CeilToInt(contentWidth / viewportWidth) - 1
            );
        }

        private float GetTargetPagePosition(int page)
        {
            int lastPage = GetPageCount();

            if (lastPage <= 0)
                return 0f;

            page = Mathf.Clamp(page, 0, lastPage);

            return page * (1f / lastPage);
        }

        private ScrollRect FindScrollRect()
        {
            var scrollRect = GetComponentInChildren<ScrollRect>();

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (scrollRect == null)
            {
                Debug.LogError("Missing ScrollRect in Children");
            }
#endif
            return scrollRect;
        }
    }
}