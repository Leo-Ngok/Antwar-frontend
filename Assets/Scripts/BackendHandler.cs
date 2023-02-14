using Helper;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace SocketConn
{
    public class BackendHandler : RemoteController
    {
        Process proc;
        StreamWriter stdin;
        StreamReader stdout;
        StreamReader stderr;
        public override Task<bool> Connect(string uri)
        {
            proc.StartInfo.FileName = uri;
            proc.Start();
            stdin = proc.StandardInput;
            stdout = proc.StandardOutput;
            stderr = proc.StandardError;
            thread.Start();
            System.Threading.Thread errThread = new System.Threading.Thread(ReadErr);
            errThread.Start();
            return default;
        }

        public override void ReplyConnectionSucceed(string token)
        {
            tokenB64 = string.Empty;
        }

        protected override void Read()
        {
            while(!proc.HasExited)
            {
                string res = stdout.ReadLine();
                if (res != null && res.Contains("{"))
                {
                    UnityEngine.Debug.Log("STDOUT:" + res);
                    HandleMsg(res);
                    // stdin.WriteLine();
                }
            }

        }

        protected override async Task Write(string buffer)
        {
            Debug.Log("Output action: " + buffer);
            await stdin.WriteLineAsync(buffer);
        }

        // Start is called before the first frame update
        protected override void Start()
        {
            base.Start();
            proc = new Process();
            proc.StartInfo.UseShellExecute = false;
            proc.StartInfo.RedirectStandardInput = true;
            proc.StartInfo.RedirectStandardOutput = true;
            proc.StartInfo.RedirectStandardError = true;
            proc.StartInfo.CreateNoWindow = true;
        }

        // Update is called once per frame
        void Update()
        {

        }

        private void OnDestroy()
        {
            if(proc.StartInfo.FileName != string.Empty)
                proc.Kill();
        }
        private void ReadErr()
        {
            while (!proc.HasExited)
            {
                string res = stderr.ReadLine();
                if (res != null && res.Contains("{"))
                {
                    Debug.Log("STDERR:" + res);
                    HandleMsg(res);
                    stdin.WriteLine();
                }
            }
        }
    }

}
