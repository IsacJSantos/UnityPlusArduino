using SerialCommunication;
using System;
using UnityEngine;

public class Servomotor : MonoBehaviour
{
    [SerializeField] private Transform _motorAxis;

    string command;
    string value;
    private void Start()
    {
        SerialCommunicationController.OnDataReceived += HandleDataReceived;
        SerialCommunicationController.OnPortOpened += OnPortOpenend;
    }

    private void OnDestroy()
    {
        SerialCommunicationController.OnDataReceived -= HandleDataReceived;
        SerialCommunicationController.OnPortOpened -= OnPortOpenend;
    }

    private void OnPortOpenend()
    {
      
    }


    private void HandleDataReceived(string data)
    {
        string[] commandLine = data.Split(':');
        
        if (commandLine.Length < 2)
            return;

        Debug.Log($"HandleDataReceived({data})");


        command = commandLine[0];
        value = commandLine[1];
        if (command == "servoR")
        {
            float angle = float.Parse(value);
            _motorAxis.localRotation = Quaternion.Euler(0, angle * -1, 0);
        }
    }
}
