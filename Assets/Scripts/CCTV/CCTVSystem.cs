using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public List<CameraModel> camerList;
    public GameObject cctvParent;
    private GameObject[] cameras;
    private int currentIndex = 0;

    void Start()
    {
        cameras = new GameObject[cctvParent.transform.childCount];
        for (int i = 0; i < cameras.Length; i++)
            cameras[i] = cctvParent.transform.GetChild(i).gameObject;

        SetActiveCamera(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            currentIndex = (currentIndex + 1) % cameras.Length;
            SetActiveCamera(currentIndex);
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            currentIndex = (currentIndex - 1 + cameras.Length) % cameras.Length;
            SetActiveCamera(currentIndex);
        }
    }

    void SetActiveCamera(int index)
    {
        for (int i = 0; i < camerList.Count; i++)
            camerList[i].prefab.SetActive(i == index);

    }
}
