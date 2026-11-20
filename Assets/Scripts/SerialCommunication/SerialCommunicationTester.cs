using UnityEngine;

namespace SerialCommunication
{
    public class SerialCommunicationTester : MonoBehaviour
    {
        public bool btn_OpenPort = false;
        public bool btn_ClosePort = false;
        [Space]
        public string messageToSend;
        public bool sendMessage = false;

        private void OnValidate()
        {
            if (btn_OpenPort == true)
            {
                btn_OpenPort = false;
                SerialCommunicationController.Instance.OpenPort();
            }
            if (btn_ClosePort == true)
            {
                btn_ClosePort = false;
                SerialCommunicationController.Instance.ClosePort();
            }
            if (sendMessage)
            {
                sendMessage = false;
                SerialCommunicationController.Instance.WriteMessage(messageToSend);
            }
        }
    }
}