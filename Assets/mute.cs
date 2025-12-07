using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class mute : MonoBehaviour
{
  
    public AudioSource music;
    public int muter = 0;
    public void muters()
    {
        if (muter % 2 == 1)
        {
            music.mute = false;
        }
        else {
            music.mute = true;
        }
        muter++;
    }
}
