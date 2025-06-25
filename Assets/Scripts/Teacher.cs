using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Teacher : MonoBehaviour
{
    public List<Transform> spawnpoints = new List<Transform>();
    public List<Transform> items = new List<Transform>();
    public Transform parent;
    public static int[] current = new int[3];

    private int index;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            while (true)
            {
                index = Random.Range(0, items.Count);
                if (!current.Contains(index))
                {
                    current[i] = index;
                    break;
                }
            }

            Instantiate(items[index], spawnpoints[i].position, Quaternion.identity, parent);
            
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
