using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
public class Info_Bars_Script : MonoBehaviour

{

    public GameObject Bar_Controller;
    public GameObject Health_Controller;
    public GameObject Stamina_Controller;
    public GameObject Hunger_Controller;
    //---------------------------------------------------------------------------------\\
    public int Health_Bar_Total;
    public int Health_Bar_Current;
    //---------------------------------------------------------------------------------\\
    public int Stamina_Bar_Total;
    public int Stamina_Bar_Current;
    //---------------------------------------------------------------------------------\\
    public int Hunger_Bar_Total;
    public int Hunger_Bar_Current;
    //---------------------------------------------------------------------------------\\
    public GameObject Health_Bar_Unit;
    public GameObject Stamina_Bar_Unit;
    public GameObject Hunger_Bar_Unit;
    //---------------------------------------------------------------------------------\\
    public GameObject Health_Num_Display;
    public GameObject Stamina_Num_Display;
    public GameObject Hunger_Num_Display;
    //---------------------------------------------------------------------------------\\
    Vector2 Health_Bar_Unit_Position;
    Vector2 Stamina_Bar_Unit_Position;
    Vector2 Hunger_Bar_Unit_Position;
    //---------------------------------------------------------------------------------\\






    void Start()
    {
        Health_Bar_Unit_Position = Health_Bar_Unit.GetComponent<RectTransform>().position;
        Stamina_Bar_Unit_Position = Stamina_Bar_Unit.GetComponent<RectTransform>().position;
        Hunger_Bar_Unit_Position = Hunger_Bar_Unit.GetComponent<RectTransform>().position;
        for (int i = 0; i < Health_Bar_Total; i++)
        {
            if (i >= 25)
            {
                break;
            }
            if (i < 25)
            {
                Instantiate(Health_Bar_Unit, Health_Bar_Unit_Position + new Vector2(Health_Bar_Unit_Position.x + (i * 10), 0f), Quaternion.identity, Health_Controller.transform);
            }
        }
        for (int i = 0; i < Stamina_Bar_Total; i++)
        {
            if (i >= 100)
            {
                break;
            }
            if (i < 100)
            {
               Instantiate(Stamina_Bar_Unit, Stamina_Bar_Unit_Position + new Vector2(Stamina_Bar_Unit_Position.x + (i * 5),  0f), Quaternion.identity, Stamina_Controller.transform);
            }
        }
        for (int i = 0; i < Hunger_Bar_Total; i++)
        {
            if (i >= 10)
            {
                break;
            }
            if (i < 10)
            {
                Instantiate(Hunger_Bar_Unit, Hunger_Bar_Unit_Position + new Vector2(Hunger_Bar_Unit_Position.x + (i * 10), 0f), Quaternion.identity, Hunger_Controller.transform);
            }
        }
        Hunger_Bar_Unit.SetActive(false);
        Health_Bar_Unit.SetActive(false);
        Stamina_Bar_Unit.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        Health_Num_Display.GetComponent<TextMeshProUGUI>().text = Health_Bar_Current.ToString() + "/" + Health_Bar_Total.ToString();
        Stamina_Num_Display.GetComponent<TextMeshProUGUI>().text = Stamina_Bar_Current.ToString() + "/" + Stamina_Bar_Total.ToString();
        Hunger_Num_Display.GetComponent<TextMeshProUGUI>().text = Hunger_Bar_Current.ToString() + "/" + Hunger_Bar_Total.ToString();

        


    }
}

