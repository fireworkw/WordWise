using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class board : MonoBehaviour
{
    public static readonly KeyCode[] keys = new KeyCode[] { KeyCode.A, KeyCode.B, KeyCode.C, KeyCode.D, KeyCode.E, KeyCode.F, KeyCode.G, KeyCode.H, KeyCode.I, KeyCode.J, KeyCode.K, KeyCode.L,
KeyCode.M, KeyCode.N, KeyCode.O, KeyCode.P, KeyCode.Q, KeyCode.R,
KeyCode.S, KeyCode.T, KeyCode.U, KeyCode.V, KeyCode.W, KeyCode.X,
KeyCode.Y, KeyCode.Z
};
    [Header("State")]
    public tile.state empty;
   // public tile.state filled;
    public tile.state correct;
    public tile.state semi_correct;
    public tile.state fault;

    public bool hide=false;
    public Text hint;
    public Button try_again;
    public Button Newword;
    public int counter;
    public int rowIndex;
    public int colIndex;
    public string[] solution;
    public string[] vaildwords;
    public row[] rows;
    public string answer;
    private void Awake()
    {
        rows= GetComponentsInChildren<row>();
    }
    public void Start()
    {
        loaddata();
        setword();
    }
    public void restart() {
        for (int i = 0; i < 6; i++) {
            for (int j = 0; j < 5; j++)
            {
                rows[i].tiles[j].set('\0');
                rows[i].tiles[j].setstate(empty);
            }
        }
        colIndex= 0;
        rowIndex = 0;
    }
    public void try_() {
        restart();
        enabled = true;
    }
    public void NewWord() {
        restart();
        setword();
        enabled = true;
    }
    public void setword() { 
    answer=solution[Random.Range(0,solution.Length)];
        answer.ToLower().Trim();
        hint.text = answer;
    }
    public void sumbit(row currow) {
        string temp = answer;
        for (int i = 0; i < currow.tiles.Length; i++) {
            if (answer[i] == currow.tiles[i].letter) {
                counter++;
                currow.tiles[i].setstate(correct);
                temp = temp.Remove(i, 1);//removing the right letter
                temp = temp.Insert(i, " ");
            }
            else if (!answer.Contains(currow.tiles[i].letter)) {
                currow.tiles[i].setstate(fault);
            }
        }
        for (int i = 0; i < currow.tiles.Length; i++) {
            if (currow.tiles[i].curstate != correct && currow.tiles[i].curstate != fault) {
                if (temp.Contains(currow.tiles[i].letter))
                {
                    currow.tiles[i].setstate(semi_correct);
                    int trueindex = temp.IndexOf(currow.tiles[i].letter);
                    temp=temp.Remove(trueindex, 1);
                    temp=temp.Insert(trueindex, " ");
        
                }
                else{
                    currow.tiles[i].setstate(fault);
                }
            }
        
        }



        /*for (int i = 0; i < currow.tiles.Length; i++) {
            if (answer[i] == currow.tiles[i].letter)
            {
                
                Debug.Log("e");
                rows[rowIndex].tiles[i].setstate(correct);
            }
            else if (answer.Contains(currow.tiles[i].letter))
            {
                
                Debug.Log("ee");
                currow.tiles[i].setstate(semi_correct);
            }
            else {
                Debug.Log("eee");
                currow.tiles[i].setstate(fault);
            }
       
        }  */

        if (counter == 5) {  
        enabled=false;
        }
        counter = 0;
        rowIndex++;colIndex=0;
            if (rowIndex >= rows.Length) {
                enabled = false;
            }
    }
    public void loaddata() {

        TextAsset textfile = Resources.Load("official_wordle_all") as TextAsset;
        vaildwords=textfile.text.Split('\n');
         textfile = Resources.Load("word") as TextAsset;
        solution = textfile.text.Split('\n');
    }
    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.F8)) {
            if (!hide)
            {
                hide = true;
                hint.gameObject.SetActive(true);
            }
            else { 
            hide = false; 
              hint.gameObject.SetActive(false);
            }
        }
       
      
        if (Input.GetKeyDown(KeyCode.Backspace)) {
            colIndex = Mathf.Max(colIndex - 1, 0);
            rows[rowIndex].tiles[colIndex].set('\0');
         
        }
        else if (colIndex >= rows[rowIndex].tiles.Length)
        {
            
            if (Input.GetKeyDown(KeyCode.Return)){
                sumbit(rows[rowIndex]);
            }
        }
        else {
            for (int i = 0; i < keys.Length; i++)
            {
                if (Input.GetKeyDown(keys[i]))
                {
                    rows[rowIndex].tiles[colIndex].set((char)keys[i]);
                    colIndex++;
                    break;
                }
            }

        }
            
    }
    public void OnEnable()
    {
        try_again.gameObject.SetActive(false);
        Newword.gameObject.SetActive(false);
    }
    public void OnDisable()
    {
        try_again.gameObject.SetActive(true);
        Newword.gameObject.SetActive(true);
    }
}
