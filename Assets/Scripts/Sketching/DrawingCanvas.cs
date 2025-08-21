/* 
 * mayra barrera, 2017
 * class that reprenset a canvas (main class that receive event's)
 * 
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using TMPro;

public class DrawingCanvas : MonoBehaviour
{
    public float avgFrameRate;
    //control variables that specify user actions
    private bool drawing;
    private bool controllerVisible;
    private bool strokeVisible;

    //strokes
    private Dictionary<int, Stroke> allStrokes;
#pragma warning disable CS0414
    private bool firstStroke;
#pragma warning restore CS0414
    private int currentStrokeName;
    private int strokeCount;

    //guide
    private Vector3 startPosition;

    //classes that control user actions
    private StrokeCreationModule strokeCreation;

    //private GazeControll gazeControl;
    //private SketchingExperiment_Log log;

    //debug options
    // public TextMeshProUGUI textMesh;
    // private string textToWrite;

    private string conditionstates;
    public TextMeshProUGUI shownText;
    #region initi

    public void Awake()
    {
        //event listeners, almost all of them come from the controllers
        EventManager.Instance.AddListener<StartDrawingEvent>(StartDrawing);
        EventManager.Instance.AddListener<EndDrawingEvent>(EndDrawing);
        EventManager.Instance.AddListener<OnDrawingEvent>(UpdatePosition);

        EventManager.Instance.AddListener<NewCanvasEvent>(DeleteEverything);
        EventManager.Instance.AddListener<DeleteEvent>(DeleteBrush);


        //EventManager.Instance.AddListener<StartRotationEvent>(StartRotate);
        //EventManager.Instance.AddListener<EndRotationEvent>(EndRotate);
        //EventManager.Instance.AddListener<SetLeftControllerGameobjectEvent>(SetLeftController);
    }

    void Start()
    {
        strokeCreation = transform.GetComponent<StrokeCreationModule>();

        InitiateGlobalVariables();

    }

    private void InitiateGlobalVariables()
    {
        drawing = false;
        firstStroke = true;

        GlobalVars.Instance.currentStrokeColor = Color.black;
        GlobalVars.Instance.currentStrokeSize = 0.03f;

        GlobalVars.Instance.currentStrokeDelete = false;
        GlobalVars.Instance.currentStrokeOutlineSize = 0.03f;

        GlobalVars.Instance.useEyeTracking = true;

        allStrokes = new Dictionary<int, Stroke>();
        strokeCount = 0;
    }

    #endregion

    #region drawing
    void UpdatePosition(OnDrawingEvent e)
    {

        avgFrameRate = Time.frameCount / Time.time;
        //Debug.Log(avgFrameRate);


        //Guide State
        //results: "nothing" for when nothing is on the screen, "controller" for when only the controller, "stroke" for when only stroke, "controllerstrokes" for when both

        //STROKE
        #region Create Stroke
        if (drawing)
        {
            Debug.Log(e.transform.position);
            strokeCreation.onDrawing(e.transform);
        }
        #endregion

        //VISUAL GUIDES

        //LOG
        #region LOG
        // log.UpdateLog();
        #endregion

    }

    void StartDrawing(StartDrawingEvent e)
    {

        //Debug.Log("Start Draw");
        //standard control variables
        drawing = true;

        //Log new stroke start (position object)
        //Debug.Log(e.brush.transform.position);
        //experimentControl.StartStroke(e.brush.transform.position);

        //Create new stroke
        if (allStrokes.ContainsKey(strokeCount))
        {
            //sometimes I have an error about duplicated key, this is to avoid that error (NOT idea why the error happens)
            strokeCount++;
        }

        allStrokes.Add(strokeCount, new Stroke(strokeCount, GlobalVars.Instance.currentStrokeSize, GlobalVars.Instance.currentStrokeColor));
        strokeCreation.StartDrawing(allStrokes[strokeCount], e.brush.position);

        Debug.Log(allStrokes);

        currentStrokeName = strokeCount;
        startPosition = e.brush.position;

        //log.LogDrawingPress(strokeCount, true);

    }

    void EndDrawing(EndDrawingEvent e)
    {
        drawing = false;
        Transform control = e.brush.transform;

        //Visual Guides
        //visualGuidesControl.showGuidesType = 1;
        //visualGuidesControl.RemoveGlow();

        //Log new stroke end (position object)
        //experimentControl.EndStroke(control.position);

        //Close new stroke      
        bool exist = strokeCreation.EndDrawing(control);

        if (!exist)
        {
            //stroke
            Destroy(allStrokes[strokeCount].stroke);
            allStrokes[strokeCount].DestroyStroke();
            allStrokes.Remove(strokeCount);
            strokeCount--;
        }

        // log.LogDrawingPress(strokeCount, false);
        strokeCount++;
        currentStrokeName = -1;
        startPosition = Vector3.zero;
    }
    #endregion


    #region menuActions

    //clean whole canvas
    private void DeleteEverything(NewCanvasEvent e)
    {

        //visual guides
        // visualGuidesControl.showGuidesType = (GlobalVars.Instance.thisExperiment == GlobalVars.ExperimentPhase.drawing) ? 1 : 0;
        // visualGuidesControl.RemoveSmartGuides();

        GameObject StrokeContainer = GameObject.Find("StrokeContainer");
        foreach (Transform child in StrokeContainer.transform)
        {
            MeshFilter mf = child.GetComponent<MeshFilter>() as MeshFilter;
            Mesh mesh = mf.sharedMesh;

            Debug.Log(mesh);

        }


        //strokes
        foreach (Stroke s in allStrokes.Values)
        {
            Destroy(s.stroke);
        }

        allStrokes.Clear();
        strokeCount = 0;

        //global
        InitiateGlobalVariables();
    }

    private void DeleteBrush(DeleteEvent e)
    {
        //find nearby
        Vector3[] temp = FindNearSurface(e.position, e.right, e.up);
        int nearObject = (int)temp[0].x;

        //remove gameobject
        //Debug.Log(nearObject);
        if (allStrokes.ContainsKey(nearObject))
        {
            Destroy(allStrokes[nearObject].stroke);
            allStrokes[nearObject].DestroyStroke();
            allStrokes.Remove(nearObject);
        }

        //log.LogDelete(nearObject);
    }


    #endregion

    #region FindObjects
    private ArrayList ObjectOnCamera()
    {
        ArrayList list = new ArrayList();

        //check if strokes on Camera
        if (allStrokes.Count > 0)
        {
            foreach (KeyValuePair<int, Stroke> tempStroke in allStrokes)
            {
                Stroke currentStroke = tempStroke.Value;

                if (currentStroke.stroke.GetComponent<Renderer>().isVisible)
                {
                    list.Add(currentStroke);
                }
            }
        }

        return list;
    }

    private Vector3[] FindNearSurface(Vector3 position, Vector3 controlRight, Vector3 controlForward)
    {
        int strokeName = -1;
        float angularDistClosestToVertex = Mathf.Infinity;

        Vector3 closestVertexPosition = Vector3.zero;

        //check if there are strokes
        if (allStrokes.Count > 0)
        {
            //find the closest stroke to me
            foreach (KeyValuePair<int, Stroke> tempStroke in allStrokes)
            {
                if (tempStroke.Key != currentStrokeName)
                {
                    float toAngularVertex = Mathf.Infinity;
                    Vector3 Vertex = Vector3.zero;

                    //for each stroke calculate the distance to each vertex
                    for (int i = 0; i < tempStroke.Value.LastIndex(); i++)
                    {
                        //angular direction from controller to vertex
                        Vector3 directionToVertex = VectorMathsLibrary.DirectionBetweenPoints(position, tempStroke.Value.GetStrokePosition(i).position);
                        float angularDirection = 1.01f - Mathf.Abs(Vector3.Dot(controlForward, directionToVertex));

                        float angularDistance = VectorMathsLibrary.DistanceBetweenTwoPoints(position, tempStroke.Value.GetStrokePosition(i).position) * angularDirection;

                        if (angularDistance < toAngularVertex)
                        {
                            toAngularVertex = angularDistance;
                            Vertex = tempStroke.Value.GetStrokePosition(i).position;
                        }
                    }

                    //if closest save values
                    if (toAngularVertex < angularDistClosestToVertex)
                    {
                        strokeName = tempStroke.Key;
                        closestVertexPosition = Vertex;
                        angularDistClosestToVertex = toAngularVertex;
                    }
                }
            }
        }

        Vector3[] results = new Vector3[2];
        results[0] = new Vector3(strokeName, angularDistClosestToVertex, VectorMathsLibrary.DistanceBetweenTwoPoints(position, closestVertexPosition));
        results[1] = closestVertexPosition;

        return results;
    }
    #endregion
}
