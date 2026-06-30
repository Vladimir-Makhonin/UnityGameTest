using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PauseScript : MonoBehaviour
{

    private bool pause = false;
    public TextMeshProUGUI pauseText;

    public void pauseMethod()
    {
        pause = !pause;

        if (pause)
        {
            Time.timeScale = 0f;

            pauseText.text = "Resume";
        }
        else
        {
            Time.timeScale = 1f;

            pauseText.text = "Pause";
        }

    }


}
