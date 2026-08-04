using Unity.VisualScripting;
using UnityEngine;


public class ResultsPanel_Shower : MonoBehaviour
{
    public GameObject[] DTPO;
    public void Show() 
    { 
            foreach (var item in DTPO)
            {
                item.GetComponent<DoTweenPanel>().ShowPanel();
            }
    }
}
