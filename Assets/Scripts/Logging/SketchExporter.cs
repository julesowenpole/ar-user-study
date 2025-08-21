using UnityEngine;
using System;
using System.IO;

public class SketchExporter : MonoBehaviour
{
    public GameObject strokeContainer; // Drag StrokeContainer here in the inspector
    public string participantName = "DefaultUser";

    public void ExportSketch()
    {
        string fileName = "Sketch_" + participantName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".obj";
        string filePath = Path.Combine(Application.persistentDataPath, fileName);

        ObjExporter.Export(strokeContainer, filePath);

        Debug.Log("Sketch saved to: " + filePath);
    }
}
