using System;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace EepromProgrammerUI
{
    public partial class Form1 : Form
    {
        private EepromProgrammer _programmer;

        public Form1()
        {
            InitializeComponent();

            // theme first so font/metrics are final
            ThemeStyler.ApplyNoLayout(this, UiPalettes.Dark);

            // runtime UI
            CreateRuntimeCommands();   // adds Erase ALL / Erase Range on Write All
            InstallReadHexButtons();   // adds Read (Hex) on Read Byte + Read All

            InitializeControls();      // wire handlers for existing buttons/textboxes
        }

        // --------------------- core wiring ---------------------

        private void InitializeControls()
        {
            string[] ports = SerialPort.GetPortNames();
            comboBox_Port.Items.AddRange(ports);
            if (ports.Length > 0) comboBox_Port.SelectedIndex = 0;

            btnConnect.Click += BtnConnect_Click;
            btnReadByte.Click += BtnReadByte_Click;
            btnWriteByte.Click += BtnWriteByte_Click;
            btnReadAll.Click += BtnReadAll_Click;
            btnWriteAll.Click += BtnWriteAll_Click;
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (_programmer != null && _programmer.IsConnected())
            {
                _programmer.Disconnect();
                btnConnect.Text = "Connect";
                return;
            }

            string portName = comboBox_Port.SelectedItem?.ToString() ?? string.Empty;
            if (!int.TryParse(txtBaud.Text, out int baudRate))
            {
                AppendLog("Invalid baud rate format.");
                return;
            }

            _programmer = new EepromProgrammer(portName, baudRate);
            _programmer.OnLogMessage += AppendLog;

            try
            {
                _programmer.Connect();
                btnConnect.Text = "Disconnect";
            }
            catch (Exception ex)
            {
                AppendLog($"Connection Error: {ex.Message}");
            }
        }

        private void BtnReadByte_Click(object sender, EventArgs e)
        {
            if (_programmer == null || !_programmer.IsConnected()) { AppendLog("Not connected to a device."); return; }
            try
            {
                int address = ParseIntFlexible(txtAddress_Read.Text);
                AppendLog(_programmer.ReadByte(address));
            }
            catch (FormatException) { AppendLog("Invalid address format."); }
        }

        private void BtnWriteByte_Click(object sender, EventArgs e)
        {
            if (_programmer == null || !_programmer.IsConnected()) { AppendLog("Not connected to a device."); return; }
            try
            {
                int address = ParseIntFlexible(txtAddress_Write.Text);
                int ival = ParseIntFlexible(txtValue_Write.Text);
                if (ival < 0 || ival > 255) { AppendLog("Value must be 0..255"); return; }
                byte value = (byte)ival;

                AppendLog(_programmer.WriteByte(address, value));
            }
            catch (FormatException) { AppendLog("Invalid address or value format."); }
        }

        private void BtnReadAll_Click(object sender, EventArgs e)
        {
            if (_programmer == null || !_programmer.IsConnected()) { AppendLog("Not connected to a device."); return; }
            try
            {
                int size = ParseIntFlexible(txtSize_ReadAll.Text);
                AppendLog(_programmer.ReadAll(size));
            }
            catch (FormatException) { AppendLog("Invalid size format."); }
        }

        private void BtnWriteAll_Click(object sender, EventArgs e)
        {
            if (_programmer == null || !_programmer.IsConnected()) { AppendLog("Not connected to a device."); return; }
            try
            {
                int size = ParseIntFlexible(txtSize_WriteAll.Text);

                string raw = rtbData_WriteAll.Text.Trim();
                int val = ParseIntFlexible(raw);
                if (val < 0 || val > 255) { AppendLog("Value must be 0..255"); return; }

                AppendLog(_programmer.WriteAllFill(size, val));
            }
            catch (FormatException) { AppendLog("Invalid size/value format."); }
        }

        private void AppendLog(string message)
        {
            if (rtbLog.InvokeRequired)
            {
