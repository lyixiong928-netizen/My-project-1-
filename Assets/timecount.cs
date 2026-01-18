using UnityEngine;
using TMPro;

public class timecount : MonoBehaviour
{
    public TextMeshProUGUI text_show;
    
    private bool isRunning;
    private float time;

    void Start()
    {
        UpdateDisplay();
    }

    void Update()
    {
        if (isRunning)
        {
            time += Time.deltaTime;
            UpdateDisplay();
        }
    }

    public void StartPause()
    {
        isRunning = !isRunning;
    }

    public void Reset()
    {
        isRunning = false;
        time = 0f;
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (text_show == null) return;
        
        int min = (int)(time / 60);
        int sec = (int)(time % 60);
        int ms = (int)((time * 100) % 100);
        text_show.text = $"{min:00}:{sec:00}:{ms:00}";
    }
}
