using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class DollTagger : MonoBehaviour
{
   public List<GameObject> dolls = new List<GameObject>();

    [SerializeField] private GameObject dollParent;
    public bool isPopulated = false;

    public void Start()
    {
        if (dollParent != null)
        {
            Debug.LogWarning("Doll Parent is not assigned!");
        }

        //populate dolls list with all children of dollParent
        for(int i = 0; i < dollParent.transform.childCount; i++)
        {
            GameObject currentChild = dollParent.transform.GetChild(i).gameObject;
            if (currentChild.tag == "Doll")
            {
                dolls.Add(dollParent.transform.GetChild(i).gameObject);
            }
            
        }
        
        isPopulated = true;
        Debug.Log("DollTagger found " + dolls.Count + " dolls under " + dollParent.name);
    }

}
