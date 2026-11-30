using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public static Timer Instance;
    void Awake()
    {
        Instance = this;
    }
    public float time = 60;
    public TextMeshProUGUI timeText;
    bool isStartCount = false;

    public int number;
    //0 = normal driving
    //1 = stop but the people at there(will talking so player know)
    //2 = stop and no people there(no people talk) so player can go out at this time
    //3 = got police roadblock, the car will go slow, when near to the police player can go out now, if not enemy can catch player
    //4 = got police roadblock, the car will runaway, police will chase, this time player can try ask for help
    public bool[] isNumber;


    // Start is called before the first frame update
    void Start()
    {
        isStartCount = true;
        number = Random.Range(0, 10);

        FalseAllNumberBool();
    }

    // Update is called once per frame
    void Update()
    {
        if(isStartCount)
            time -= Time.deltaTime;

        int time2 = Mathf.RoundToInt(time);
        timeText.text = time2.ToString();

        if(number == 0)
        {
            FalseAllNumberBool();
            isNumber[0] = true;
        }
    }


    void FalseAllNumberBool()
    {
        for (int i = 0; i < number; i++)
        {
            isNumber[i] = false;
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene(0);
    }
}
