using System.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class tile : MonoBehaviour
{
    
    [System.Serializable]
    public class state {
        public Color fill;
        public Color outline;
    }
    public state curstate { get; private set; }
    public char letter { get; private set; }
    private TextMeshProUGUI text;
    public Outline outliner;
    public Image color;
    
    private void Awake()
    {
        Debug.Log("here");
        text = GetComponentInChildren<TextMeshProUGUI>();
        color = GetComponent<Image>();
        outliner = GetComponent<Outline>();

    }
    public void set(char letters) {
        letter = letters;
        text.text = letter.ToString();
    }
    public void setstate(state a) {
        curstate = a;
        outliner.effectColor = curstate.outline;
        color.color = curstate.fill;
    }
}
