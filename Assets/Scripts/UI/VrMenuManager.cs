using UnityEngine;

namespace GorrilaGore.UI
{
    public sealed class VrMenuManager : MonoBehaviour
    {
        [SerializeField] private GameObject[] menuPanels;
        [SerializeField] private GameObject defaultPanel;

        private void OnEnable()
        {
            ShowDefaultPanel();
        }

        public void ShowPanel(GameObject panel)
        {
            foreach (var candidate in menuPanels)
            {
                if (candidate != null)
                {
                    candidate.SetActive(candidate == panel);
                }
            }
            if (panel != null)
            {
                panel.SetActive(true);
            }
        }

        public void ShowDefaultPanel()
        {
            ShowPanel(defaultPanel);
        }

        public void TogglePanel(GameObject panel)
        {
            if (panel != null)
            {
                panel.SetActive(!panel.activeSelf);
            }
        }

        public void CloseAll()
        {
            foreach (var panel in menuPanels)
            {
                if (panel != null)
                {
                    panel.SetActive(false);
                }
            }
        }
    }
}
