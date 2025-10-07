using UnityEngine;
using System.Net;
using System.Text;
using System.Threading;

public class ARCarHTTPController : MonoBehaviour
{
    public float speed = 1f;      // Car speed
    private bool isRunning = false;
    private HttpListener listener;
    private Thread listenerThread;
    public int port = 8080;       // HTTP port

    void Start()
    {
        listenerThread = new Thread(StartListener);
        listenerThread.IsBackground = true;
        listenerThread.Start();
    }

    void StartListener()
    {
        listener = new HttpListener();
        listener.Prefixes.Add("http://*:8080/");  // Listen on all interfaces
        listener.Start();
        Debug.Log("HTTP Server started on port " + port);

        while (true)
        {
            var context = listener.GetContext();   // Wait for request
            var request = context.Request;
            var response = context.Response;

            string cmd = request.QueryString["cmd"];  // Read ?cmd=run or stop
            Debug.Log("Received command: " + cmd);

            if (!string.IsNullOrEmpty(cmd))
            {
                switch (cmd.ToLower())
                {
                    case "run":
                        isRunning = true;
                        break;
                    case "stop":
                        isRunning = false;
                        break;
                    case "exit":
                        isRunning = false;
                        Debug.Log("Exit command received");
                        break;
                }
            }

            string responseString = "Command received: " + cmd;
            byte[] buffer = Encoding.UTF8.GetBytes(responseString);
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();
        }
    }

    void Update()
    {
        if (isRunning)
        {
            transform.Translate(Vector3.forward * speed * Time.deltaTime);
        }
    }

    void OnApplicationQuit()
    {
        if (listener != null)
            listener.Stop();

        if (listenerThread != null && listenerThread.IsAlive)
            listenerThread.Abort();
    }
}
