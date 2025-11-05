using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class TimeLine_Controller : MonoBehaviour
{
    public GameObject Bar_Controller;
    public GameObject Choices;

    public VideoPlayer Exposition;


    int Health_Points;
    int Stamina_Points;
    int Hunger_Points;

    void Start()
    {
        Health_Points = Bar_Controller.GetComponent<Info_Bars_Script>().Health_Bar_Total;
        Stamina_Points = Bar_Controller.GetComponent<Info_Bars_Script>().Stamina_Bar_Total;
        Hunger_Points = Bar_Controller.GetComponent<Info_Bars_Script>().Hunger_Bar_Total;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
