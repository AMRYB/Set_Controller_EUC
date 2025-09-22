
using System;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace EepromProgrammerUI
{
    /// <summary>
    /// Text-based protocol to match the Arduino sketch:
    ///   W-<addr>-<val>\n
    ///   R-<addr>\n
    ///   RA\n
    ///   WA-<size>-<val>\n
    ///   WA-<start>-<size>-<val>\n
    /// 
    /// The Arduino replies with lines beginning with "OK" or "ERR".
    /// For RA it prints:
    ///   OK DUMP BEGIN
    ///   <comma separated values, 8 per line>
    ///   OK DUMP END
    /// </summary>
    public class EepromProgrammer
    {
        private readonly SerialPort _serialPort;
        public event Action<string> OnLogMessage;

        public EepromProgrammer(string portName, int baudRate)
        {
            _serialPort = new SerialPort(portName, baudRate)
            {
                DtrEnable = true,
                RtsEnable = true,
                NewLine = "\n",
                ReadTimeout = 3000,
                WriteTimeout = 3000,
                Encoding = Encoding.ASCII
            };
        }

        private void Log(string msg) => OnLogMessage?.Invoke(msg);

        public void Connect()
        {
            if (_serialPort.IsOpen) return;
            _serialPort.Open();
            Thread.Sleep(200); // allow Arduino reset (native USB)
            // Drain any greeting lines
            try
            {
                var start = DateTime.UtcNow;
                while ((DateTime.UtcNow - start).TotalMilliseconds < 800)
                {
                    if (_serialPort.BytesToRead > 0)
                    {
                        string line = _serialPort.ReadLine();
                        if (!string.IsNullOrWhiteSpace(line))
                            Log(line.Trim());
                    }
                    else Thread.Sleep(20);
                }
            }
            catch { /* ignore */ }
            Log("PC: Connected.");
        }

        public void Disconnect()
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
                Log("PC: Disconnected.");
            }
        }

        public bool IsConnected() => _serialPort.IsOpen;

        private string SendAndWaitSingle(string cmd)
        {
            _serialPort.DiscardInBuffer();
            _serialPort.WriteLine(cmd);
            // Read single result line
            string line = _serialPort.ReadLine().Trim();
            // If Arduino echoed commands or printed extra info, skip until OK/ERR shows up
            int guard = 0;
            while (!(line.StartsWith("OK") || line.StartsWith("ERR")) && guard < 50)
            {
                Log(line);
                line = _serialPort.ReadLine().Trim();
                guard++;
            }
            return line;
        }

        public string WriteByte(int address, int value)
        {
            string cmd = $"W-{address}-{value}";
            string resp = SendAndWaitSingle(cmd);
            Log($"PC> {cmd}");
            Log(resp);
            return resp;
        }

        public string ReadByte(int address)
        {
            string cmd = $"R-{address}";
            string resp = SendAndWaitSingle(cmd);
            Log($"PC> {cmd}");
            Log(resp);
            return resp;
        }

        public string ReadAll(int sizeToShow = -1)
        {
            // Request full dump; optionally truncate display
            _serialPort.DiscardInBuffer();
            _serialPort.WriteLine("RA");
            Log("PC> RA");

            var sb = new StringBuilder();
            bool started = false;
            int captured = 0;

            var timeoutAt = DateTime.UtcNow.AddSeconds(5);
            while (DateTime.UtcNow < timeoutAt)
            {
                string line = _serialPort.ReadLine().Trim();
                if (line.StartsWith("OK DUMP BEGIN"))
                {
                    started = true;
                    sb.AppendLine(line);
                    continue;
                }
                if (line.StartsWith("OK DUMP END"))
                {
                    sb.AppendLine(line);
                    break;
                }
                if (!started)
                {
                    // log preface text
                    Log(line);
                    continue;
                }

                if (sizeToShow > -1)
                {
                    // Truncate the CSV values to requested count
                    var parts = line.Split(',');
                    int remaining = sizeToShow - captured;
                    if (remaining <= 0) continue;

                    if (parts.Length > remaining)
                    {
                        var keep = string.Join(",", parts, 0, remaining);
                        sb.AppendLine(keep);
                        captured += remaining;
                    }
                    else
                    {
                        sb.AppendLine(line);
                        captured += parts.Length;
                    }
                }
                else
                {
                    sb.AppendLine(line);
                }
            }
            string result = sb.ToString().TrimEnd();
            Log(result);
            return result;
        }

        public string WriteAllFill(int size, int value)
        {
            string cmd = $"WA-{size}-{value}";
            string resp = SendAndWaitSingle(cmd);
            Log($"PC> {cmd}");
            Log(resp);
            return resp;
        }

        public string WriteAllFillRange(int start, int size, int value)
        {
            string cmd = $"WA-{start}-{size}-{value}";
            string resp = SendAndWaitSingle(cmd);
            Log($"PC> {cmd}");
            Log(resp);
            return resp;
        }


        public string ReadAllHex()
        {
            _serialPort.DiscardInBuffer();
            _serialPort.WriteLine("RAH");
            Log("PC> RAH");

            var sb = new System.Text.StringBuilder();
            bool started = false;
            var timeoutAt = DateTime.UtcNow.AddSeconds(6);

            while (DateTime.UtcNow < timeoutAt)
            {
                string line = _serialPort.ReadLine().Trim();
                if (line.StartsWith("OK HEX DUMP BEGIN"))
                {
                    started = true;
                    sb.AppendLine(line);
                    continue;
                }
                if (line.StartsWith("OK HEX DUMP END"))
                {
                    sb.AppendLine(line);
                    break;
                }
                if (!started)
                {
                    Log(line);
                    continue;
                }
                sb.AppendLine(line);
            }
            string result = sb.ToString().TrimEnd();
            Log(result);
            return result;
        }

        public string EraseAll()
        {
            string resp = SendAndWaitSingle("ER");
            Log("PC> ER");
            Log(resp);
            return resp;
        }

        public string EraseRange(int start, int size)
        {
            string cmd = $"ER-{start}-{size}";
            string resp = SendAndWaitSingle(cmd);
            Log($"PC> {cmd}");
            Log(resp);
            return resp;
        }
    }

}