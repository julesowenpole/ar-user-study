using System;
using UnityEngine;

public class PoseData
{

    public string data;

    public PoseData(Vector3 leftControllerPosition, Vector3 rightControllerPosition, Vector3 userPosition, Quaternion leftControllerRotation, Quaternion rightControllerRotation, Quaternion userRotation)
    {

        data = leftControllerPosition.ToString("F4") + "," +
               leftControllerRotation.ToString("F4") + "," +
               rightControllerPosition.ToString("F4") + "," +
               rightControllerRotation.ToString("F4") + "," +
               userPosition.ToString("F4") + "," +
               userRotation.ToString("F4");
    }

    public override string ToString()
    {
        return data;
    }
}