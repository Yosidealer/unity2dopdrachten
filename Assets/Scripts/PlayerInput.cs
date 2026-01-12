using System.IO;
using System.Net.NetworkInformation;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private float _speed = 5;
    private int _score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            print("Wpressed");
            transform.position += (new Vector3(0, 1, 0) * Time.deltaTime * _speed);
        }
        if (Input.GetKey(KeyCode.A))
        {
            print("Apressed");
            transform.position += (new Vector3(-1, 0, 0) * Time.deltaTime * _speed);
        }
        if (Input.GetKey(KeyCode.S))
        {
            print("Spressed");
            transform.position += (new Vector3(0, -1, 0) * Time.deltaTime * _speed);
        }
        if (Input.GetKey(KeyCode.D))
        {
            print("Dpressed");
            transform.position += (new Vector3(1, 0, 0) * Time.deltaTime * _speed);
        }
    }
}
