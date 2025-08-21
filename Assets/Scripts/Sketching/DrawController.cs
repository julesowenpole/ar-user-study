/* 
 * mayra barrera, 2021
 * edited and updated by jules owen-pole, 2025
 * script for drawing control
 * 
 */

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class DrawController : MonoBehaviour
{
    public string _name;

    private InputDevice rightHandDevice;
    private bool lastButtonState = false;

    public bool _drawing;
    public GameObject brush;

    public bool tempState = false;

    //toucpad initials
    public bool _delete;
    public bool stateTouchpad = false;
    //private bool lastTouchpadState = false;

    public InputActionReference triggerAction;


    public void Start()
    {
        //get info for drawing
        _name = gameObject.name;
        _drawing = false;
        _delete = false;

        //triggerAction.Enable();
        //triggerAction.action.performed += ctx => Debug.Log("Trigger Pressed");
       


        GlobalVars.Instance.thisExperiment = GlobalVars.ExperimentPhase.drawing;

    }

    public void Update()
    {

        //if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger)) Debug.Log("Trigger Pressed");

        //send position for drawing
        EventManager.Instance.QueueEvent(new OnDrawingEvent(brush.transform));

        //check if trigger pressed and print
        if (OVRInput.Get(OVRInput.RawButton.RIndexTrigger))
        {
            tempState = true;
        }
        else
        {
            tempState = false;
        }

        //if state of the button changed since last frame
        if (tempState != lastButtonState)
        {
            OnTriggerClick(tempState);
            lastButtonState = tempState;
        }

    }

    public void SaveStrokes()
    {
        GlobalVars.Instance.thisExperiment = GlobalVars.ExperimentPhase.finish;
        EventManager.Instance.TriggerEvent(new NewCanvasEvent());
    }


    public void OnTriggerClick(bool value)
    {
        if (value)
        {
            _drawing = true;
            EventManager.Instance.QueueEvent(new StartDrawingEvent(brush.transform));
        }

        else
        {
            _drawing = false;
            EventManager.Instance.QueueEvent(new EndDrawingEvent(brush.transform));
        }
    }
}
