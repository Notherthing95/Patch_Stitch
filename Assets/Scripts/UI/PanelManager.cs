using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 呼んだパネルを表示する、その他は隠す
/// </summary>
public class PanelManager : MonoBehaviour
{
    [System.Serializable]
    public class Panels
    {
        [Header("パネルの名前")]
        public string PanelName;
        [Header("対象のパネル")]
        public GameObject PanelObject;
        [Header("そのパネルに移動した際、最初に選択されるボタン")]
        public GameObject FirstSelectButton;
    }

    [SerializeField] Panels[] panels;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (panels.Length > 0)
            SetPanel(panels[0].PanelName);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetPanel(string panelName)
    {
        foreach(Panels panel in panels)
        {
            if(panel.PanelName == panelName)
            {
                panel.PanelObject.SetActive(true);

                if (EventSystem.current != null)
                    EventSystem.current.SetSelectedGameObject(panel.FirstSelectButton);
            }
            else
            {
                panel.PanelObject.SetActive(false);
            }
        }
    }
}
