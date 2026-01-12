using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.FilePathAttribute;

public class Coinspawner : MonoBehaviour
{
    [SerializeField] private GameObject _coinPrefeb;
   [SerializeField] private List<Transform> _coinSpawnLocations = new List<Transform>();




    [SerializeField] private GameObject _coin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Transform spawnLocation in _coinSpawnLocations)
        {
            Instantiate(_coinPrefeb, spawnLocation.position, spawnLocation.rotation);
        }
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
