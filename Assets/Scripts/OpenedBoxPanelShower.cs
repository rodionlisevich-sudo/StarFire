using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class OpenedBoxPanelShower : MonoBehaviour
{
    public TextMeshProUGUI MoneyText;
    public TextMeshProUGUI ExpText;
    public TextMeshProUGUI GoldText;

    public GameObject BackButton;

    
    public void Show()
    {
        MoneyText.GetComponent<DoTweenPanel>().ShowPanel();
        ExpText.GetComponent<DoTweenPanel>().ShowPanel();
        GoldText.GetComponent<DoTweenPanel>().ShowPanel();
        BackButton.GetComponent<DoTweenPanel>().ShowPanel();
    }

}
