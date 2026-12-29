using SerialCommunication;
using UnityEngine;

public class RadarController : MonoBehaviour
{
    [SerializeField] private LineRenderer _lineRenderer;
    [SerializeField] private Transform _head;
    [SerializeField] private Transform _end;
    [SerializeField] private GameObject _detectedObjPrefab;

    [Space]
    [SerializeField] private float _maxDistance = 40;
    [SerializeField] private float _minDistance = 1;

    string command;
    string value;


    private void Awake()
    {
        SerialCommunicationController.OnDataReceived += HandleDataReceived;
    }

    private void OnDestroy()
    {
        SerialCommunicationController.OnDataReceived -= HandleDataReceived;
    }

    private void HandleDataReceived(string data)
    {
        string[] commandLine = data.Split(':');

        if (commandLine.Length < 2)
            return;

        command = commandLine[0];
        value = commandLine[1];

        if (command == "distance")
        {
            float distance = Mathf.Clamp(float.Parse(value), _minDistance, _maxDistance);
            _end.localPosition = new Vector3(_end.localPosition.x, _end.localPosition.y, distance);
            if (distance < _maxDistance)
                InstantiateDetectedObj();
        }
    }

    private void Update()
    {
        _lineRenderer.SetPosition(0, _head.position);
        _lineRenderer.SetPosition(1, _end.position);
    }

    private void InstantiateDetectedObj()
    {
        GameObject obj = Instantiate(_detectedObjPrefab, _end.position, _end.rotation);
        obj.SetActive(true);
        Destroy(obj, 1);
    }

}
