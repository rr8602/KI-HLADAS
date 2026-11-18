using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace KI_HLADAS
{
    /// <summary>
    /// 화면 전환 중앙 관리 - 네비게이션 반복 코드 제거
    /// </summary>
    internal class Navigator
    {
        private readonly List<CButton> _navButtons = new List<CButton>();
        private readonly Dictionary<CButton, Form> _routes = new Dictionary<CButton, Form>();
        private readonly HashSet<CButton> _restrictedButtons = new HashSet<CButton>();
        private bool _isLocked = false;
        private Action _hideAllAction;

        public bool IsLocked => _isLocked;

        public Navigator(Action hideAllAction)
        {
            _hideAllAction = hideAllAction;
        }

        /// <summary>
        /// 버튼과 대상 폼을 등록
        /// </summary>
        public void AddRoute(CButton button, Form targetForm, bool restrictDuringTest = false)
        {
            _navButtons.Add(button);
            _routes[button] = targetForm;
            if (restrictDuringTest)
                _restrictedButtons.Add(button);
        }

        /// <summary>
        /// 선택된 버튼의 화면으로 전환
        /// </summary>
        public void Navigate(CButton selected)
        {
            if (_isLocked && _restrictedButtons.Contains(selected))
                return;

            foreach (var btn in _navButtons)
                btn.SetCheck(btn == selected);

            _hideAllAction?.Invoke();

            if (_routes.TryGetValue(selected, out Form target) && target != null)
                target.Show();
        }

        /// <summary>
        /// 모든 네비게이션 체크 해제
        /// </summary>
        public void ClearAll()
        {
            foreach (var btn in _navButtons)
                btn.SetCheck(false);
        }

        /// <summary>
        /// 검사 중 제한 버튼 비활성화
        /// </summary>
        public void Lock()
        {
            _isLocked = true;
            foreach (var btn in _restrictedButtons)
                btn.Enabled = false;
        }

        /// <summary>
        /// 검사 완료 후 모든 버튼 활성화
        /// </summary>
        public void Unlock()
        {
            _isLocked = false;
            foreach (var btn in _navButtons)
                btn.Enabled = true;
        }
    }
}
