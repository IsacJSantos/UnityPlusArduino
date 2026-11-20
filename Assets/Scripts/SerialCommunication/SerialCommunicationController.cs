using UnityEngine;
using System.IO.Ports;
using System.Threading;
using System;

namespace SerialCommunication
{
    public class SerialCommunicationController : MonoBehaviour
    {
        [Header("Setup")]
        [SerializeField] private SeraialPortConfig _serialPortConfig;
        [SerializeField] private bool _openOnStart = false;

        private SerialPort _serialPort;
        private Thread _readThread;
        private CancellationTokenSource _cts;

        private bool _dataReceived = false;
        private string _receivedData = "";

        public static SerialCommunicationController Instance;

        public static Action<string> OnDataReceived;
        public static Action OnPortOpened;
        public static Action OnPortClosed;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {
            if (_openOnStart)
                OpenPort(_serialPortConfig);
        }

        public void OpenPort(SeraialPortConfig config = null)
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                Debug.LogError("Serial port is already open.");
                return;
            }

            if (config == null)
                config = _serialPortConfig;

            _serialPort = new SerialPort
            {
                PortName = config.PortName,
                BaudRate = config.BaudRate,
                Parity = config.Parity,
                DataBits = config.DataBits,
                StopBits = config.StopBits,
                Handshake = config.Handshake,
            };

            try
            {
                _serialPort.Open();
                _cts = new CancellationTokenSource();
                _readThread = new Thread(() => ReadSerialData(_cts.Token));
            }
            catch (Exception e)
            {
                throw new Exception($"Error opening serial port: {e.Message}");
            }

            if (_serialPort.IsOpen)
            {
                Debug.Log($"Serial port {config.PortName} opened successfully.");
                _readThread.Start();
                OnPortOpened?.Invoke();
            }
        }

        public void ClosePort()
        {
            if (_serialPort == null || _serialPort.IsOpen == false)
            {
                Debug.LogError("Serial port is not open.");
                return;
            }

            ClosePortAndCancelReadThread();
            OnPortClosed?.Invoke();
        }

        private void OnDestroy()
        {
            ClosePortAndCancelReadThread();
        }

        void Update()
        {
            if (_dataReceived)
            {
                _dataReceived = false;
                OnDataReceived?.Invoke(_receivedData);
                Debug.Log($"Arduino: {_receivedData}");
            }
        }

        public void WriteMessage(string message)
        {
            if (string.IsNullOrEmpty(message)) return;

            if (_serialPort != null && _serialPort.IsOpen)
            {
                Debug.Log("Sending message: " + message);
                _serialPort.WriteLine(message);
            }
            else
            {
                Debug.LogWarning("Serial port is not open. Cannot send message.");
            }
        }

        private void ReadSerialData(CancellationToken cancellationToken)
        {
            while (true)
            {
                try
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        Debug.Log("Cancellation requested.");
                        break;
                    }

                    _receivedData = _serialPort.ReadLine();
                    _dataReceived = true;
                }
                catch (TimeoutException)
                {
                    throw;
                }
            }

            Debug.Log("Exiting ReadSerialData thread.");
        }

        private void ClosePortAndCancelReadThread()
        {
            if (_serialPort != null && _serialPort.IsOpen)
                _serialPort.Close();

            if (_cts != null)
                _cts.Cancel();

            if (_readThread != null && _readThread.IsAlive)
            {
                _readThread.Join(5000); // Wait for the thread to finish, with a timeout of 5 seconds
            }

            if (_cts != null)
                _cts.Dispose();
        }
    }

    [System.Serializable]
    public class SeraialPortConfig
    {
        public string PortName;
        public int BaudRate = 9600;
        public Parity Parity;
        public int DataBits = 8;
        public StopBits StopBits = StopBits.One;
        public Handshake Handshake;
        public SeraialPortConfig(string portName, int baudRate, Parity parity, int dataBits, StopBits stopBits, Handshake handshake)
        {
            PortName = portName;
            BaudRate = baudRate;
            Parity = parity;
            DataBits = dataBits;
            StopBits = stopBits;
            Handshake = handshake;
        }
    }
}