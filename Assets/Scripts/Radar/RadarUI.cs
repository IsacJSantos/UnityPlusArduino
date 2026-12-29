using SerialCommunication;
using TMPro;
using UnityEngine;

public class RadarUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _turnOnOffText;

    private bool _radarIsOn;

    private const string ON_TEXT = "Turn On";
    private const string OFF_TEXT = "Turn Off";
    public void OnClick_ToggleRadar()
    {
        _radarIsOn = !_radarIsOn;
        _turnOnOffText.text = _radarIsOn ? OFF_TEXT : ON_TEXT;
        SerialCommunicationController.Instance.WriteMessage($"toggleRadar:{_radarIsOn}");
    }

    public void OnValueChange_RadarSpeed(float value)
    {
        SerialCommunicationController.Instance.WriteMessage($"radarSpeed:{value}");
    }
}
