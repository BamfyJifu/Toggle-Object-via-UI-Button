using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleObject : MonoBehaviour
{
    public GameObject[] ObjectsToToggle; // Array of GameObjects to toggle

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void whenButtonClicked()
    {
        // Loop through each GameObject in the array
        foreach (GameObject obj in ObjectsToToggle)
        {
            // Toggle the active state of each GameObject
            obj.SetActive(!obj.activeInHierarchy);
        }
    }
}