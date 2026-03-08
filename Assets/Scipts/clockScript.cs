using System;
using UnityEngine;

public class clockScript : MonoBehaviour
{
    [SerializeField]
    Transform hourPivot, minutePivot, secondPivot;
    
    void Update()
    {
        Debug.Log(DateTime.Now.Hour);
        hourPivot.localRotation = Quaternion.Euler(0f, 0f, -30f * (float)DateTime.Now.TimeOfDay.TotalHours);
        minutePivot.localRotation = Quaternion.Euler(0f, 0f, -6f * (float)DateTime.Now.TimeOfDay.TotalMinutes);
        secondPivot.localRotation = Quaternion.Euler(0f, 0f, -6f * (float)DateTime.Now.TimeOfDay.TotalSeconds);
    }
}
