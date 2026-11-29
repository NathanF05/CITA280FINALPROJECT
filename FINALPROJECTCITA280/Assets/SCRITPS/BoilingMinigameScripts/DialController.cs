using System;
using System.IO.Ports;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class DialController : MonoBehaviour
{
    private Camera myCam;
    private Vector3 dialPosition;


    public bool canTurn = true;
    public int heatValue = 0;
    public float snapTo = 0;
    public int baudRate = 9600;
    public string expectedHandshake = "ARDUINO_READY";

    string dataToProcess;
    private SerialPort serialPort;
    private Thread readThread;

    private string latestData = "";

    private bool isRunning;

    private bool usingArduino; // value for selecting to use alt controller

    private int turnVal;


    private void Start()
    {
        // need to read an input value from UI team about using the alternative controller
        // if a boolean and it is false, the mouse will just be used and the ConnectToArduino method will not be called
        if (usingArduino)
        {
            ConnectToArduino();
        }
        


        myCam = Camera.main;

        dialPosition = gameObject.transform.position;
    }

    void ConnectToArduino()
    {
        string[] ports = SerialPort.GetPortNames();
        foreach (string portName in ports)
        {

            // On macOS/Linux, filter out non-USB system ports to speed up scanning

            if (Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor)

            {

                if (!portName.Contains("usbmodem") && !portName.Contains("usbserial")) continue;

            }

            else if (Application.platform == RuntimePlatform.LinuxPlayer || Application.platform == RuntimePlatform.LinuxEditor)
            {

                if (!portName.Contains("ttyACM") && !portName.Contains("ttyUSB")) continue;

            }

            try

            {

                SerialPort testPort = new SerialPort(portName, baudRate);

                testPort.ReadTimeout = 100;

                testPort.DtrEnable = true; // Resets most Arduinos on connect

                testPort.Open();



                // Wait briefly for Arduino reset/boot message or send a ping

                Thread.Sleep(1500);

                testPort.WriteLine("PING");



                string response = testPort.ReadLine().Trim();

                if (response == expectedHandshake)

                {

                    serialPort = testPort;

                    serialPort.ReadTimeout = 50;

                    StartReading();

                    Debug.Log($"Connected to Arduino on {portName}");

                    return;

                }



                testPort.Close();

            }

            catch (Exception)

            {

                // Port busy or not an Arduino; move to next port

            }
        }
        Debug.LogWarning("No matching Arduino found.");

    }

    void StartReading()
    {
        isRunning = true;
        readThread = new Thread(ReadLoop);
        readThread.IsBackground = true;
        readThread.Start();

    }

    void ReadLoop()

    {

        while (isRunning && serialPort != null && serialPort.IsOpen)

        {

            try

            {

                string line = serialPort.ReadLine();

                lock (this)

                {

                    latestData = line;

                }

            }

            catch (TimeoutException) { }

            catch (Exception) { break; }

        }

    }


    private void Update()
    {
        dataToProcess = "";
        lock (this)
        {
            if (!string.IsNullOrEmpty(latestData))

            {

                dataToProcess = latestData;

                latestData = "";

            }
        }

        if (!string.IsNullOrEmpty(dataToProcess))

        {

            // Use your Arduino input here

            turnVal = int.Parse(dataToProcess);

        }

        if (canTurn)
        {
            float newAngle = 0;
            if (usingArduino)
            {
                newAngle = (turnVal * 360 / 1023);
            }
            else
            {


                Vector2 mousePos = (Vector2)myCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                if (Mouse.current.leftButton.isPressed)
                {
                    Vector3 mouseToDial = (Vector3)Mouse.current.position.ReadValue() - dialPosition;

                    // Translate rotation to 360 degrees
                    newAngle = Mathf.Atan2(mouseToDial.y, mouseToDial.x) * Mathf.Rad2Deg;
                }
            }

            if (newAngle < 0)
            {
                newAngle += 360;
            }


            // Determine where the dial should snap to
            if (0 <= newAngle && newAngle >= 315)
            {
                if (snapTo == 270)
                {
                    snapTo = 0;
                    heatValue = 0;
                }
            }
            else if (newAngle < 315 && newAngle >= 225)
            {
                if (snapTo == 0 || snapTo == 180)
                {
                    snapTo = 270;

                    heatValue = 1;
                }
            }
            else if (newAngle < 225 && newAngle >= 135)
            {
                if (snapTo == 270 || snapTo == 90)
                {
                    snapTo = 180;

                    heatValue = 2;
                }
            }
            else if (newAngle < 135 && newAngle >= 90)
            {
                if (snapTo == 180)
                {
                    snapTo = 90;

                    heatValue = 3;
                }
            }

                    // Rotate the dial to its new position
                    //transform.eulerAngles = new Vector3(0, 0, snapTo);
                }
            }
        }