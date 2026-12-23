using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level2Handler : MonoBehaviour
{
    private List<FloorTile> floors = new List<FloorTile>();

    [SerializeField] private float initialDisplayTime = 5f;
    [SerializeField] private float displayDuration = 0.25f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] floorObjects =
            GameObject.FindGameObjectsWithTag("Floor");

        System.Array.Sort(floorObjects, (a, b) =>
            a.name.CompareTo(b.name)
        );

        foreach (GameObject floor in floorObjects)
        {
            FloorTile floorTile = floor.GetComponent<FloorTile>();

            if (floorTile != null)
            {
                floors.Add(floorTile);
            }
        }

        StartCoroutine(ShowFloors());
    }

    IEnumerator ShowFloors()
    {
        yield return new WaitForSeconds(initialDisplayTime);

        foreach (FloorTile floor in floors)
        {
            if (!floor.IsPermanent)
            {
                floor.GetComponent<MeshRenderer>().enabled = false;
            }
        }

        while (true)
        {
            foreach (FloorTile floor in floors)
            {
                if (floor.IsPermanent)
                    continue;

                MeshRenderer meshRenderer =
                    floor.GetComponent<MeshRenderer>();

                meshRenderer.enabled = true;

                yield return new WaitForSeconds(displayDuration);

                if (!floor.IsPermanent)
                {
                    meshRenderer.enabled = false;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
