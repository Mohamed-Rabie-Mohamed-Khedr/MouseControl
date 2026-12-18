using Gma.System.MouseKeyHook;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using System.Text;
using Microsoft.Win32;

namespace MRC;

class Program
{
    public static bool controlRoomIsRun;

    const uint INPUT_MOUSE = 0;
    const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    const uint MOUSEEVENTF_LEFTUP = 0x0004;
    const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    const uint MOUSEEVENTF_RIGHTUP = 0x0010;
    const int VK_LBUTTON = 0x01;
    const int MoveIntervalMs = 15;
    const int InitialPauseMs = 400;
    const int NudgeMultiplier = 3;
    const double MinSpeed = 1;
    const double MaxSpeed = 25;

    static Mutex? mutex;
    static double speed = 3.5;
    static bool isRun = true, isUp, isDown, isLeft, isRight;
    static Keys up = Keys.Up, down = Keys.Down, right = Keys.Right, left = Keys.Left, mouseLeft = Keys.Insert, mouseRight = Keys.End, dragAndDrop = Keys.RControlKey, onAndOff = Keys.LControlKey;
    static IKeyboardMouseEvents? m_GlobalHook;
    static NotifyIcon? trayIcon;
    static StatusIndicator? statusIndicator;
    static System.Windows.Forms.Timer? moveTimer;
    /// <summary>Timestamp (UTC ticks) until which the pointer stays paused after the initial light step.</summary>
    static long resumeMoveAt;
    /// <summary>Fractional pixels carried over between ticks so fractional sensitivities stay exact.</summary>
    static double remainderX, remainderY;

    /// <summary>Folder where settings are stored (roaming, no admin rights required).</summary>
    static string ConfigDirectory => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Mouse Manager");

    static string ConfigPath => Path.Combine(ConfigDirectory, "save.txt");

    [DllImport("user32.dll")]
    static extern short GetAsyncKeyState(int vKey);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll", SetLastError = true)]
    static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [StructLayout(LayoutKind.Sequential)]
    struct INPUT
    {
        public uint type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [STAThread]
    static void Main()
    {
        // The mutex is stored in a static field so it is never garbage collected
        // (a local variable could be collected and release the lock too early).
        mutex = new Mutex(true, "0Mouse Manager", out bool createdNew);

        if (!createdNew)
        {
            MessageBox.Show("The Program Is Already Run", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            m_GlobalHook = Hook.GlobalEvents();
            m_GlobalHook.KeyDown += IsKeyDown;
            m_GlobalHook.KeyUp += IsKeyUp;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not install the keyboard hook:{Environment.NewLine}{ex.Message}", Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        AddToStartup();
        LoadSettings();
        CreateTrayIcon();
        ShowStatusIndicator();

        // Movement runs on a timer instead of relying on the OS key-repeat rate,
        // which makes it smooth and independent of the keyboard settings.
        moveTimer = new System.Windows.Forms.Timer { Interval = MoveIntervalMs };
        moveTimer.Tick += MoveTick;
        moveTimer.Start();

        Application.Run();

        moveTimer.Stop();
        moveTimer.Dispose();
        m_GlobalHook.Dispose();
        if (trayIcon != null)
        {
            trayIcon.Visible = false;
            trayIcon.Dispose();
        }
        statusIndicator?.Dispose();
        mutex.Dispose();
    }

    const string RunKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

    /// <summary>
    /// Registers a per-user logon task that starts the program with full privileges
    /// WITHOUT a UAC prompt at sign-in, and removes any Run-key entry.
    /// A "requireAdministrator" executable inside a Run key asks for UAC on every
    /// logon, which is why the program used to silently fail to start with Windows.
    /// </summary>
    static void AddToStartup()
    {
        try
        {
            string productName = Application.ProductName ?? string.Empty;
            string exePath = Application.ExecutablePath;
            string taskName = LogonTaskName(productName);

            // Detect a previous registration so the first-run hint only shows once.
            bool hadRunEntry = false;
            try
            {
                using RegistryKey? lm = Registry.LocalMachine.OpenSubKey(RunKeyPath, false);
                using RegistryKey? cu = Registry.CurrentUser.OpenSubKey(RunKeyPath, false);
                hadRunEntry = lm?.GetValue(productName) != null || cu?.GetValue(productName) != null;
            }
            catch
            {
                // Read-only probe: ignore, the check below covers it.
            }

            bool hadTask = LogonTaskExists(taskName);
            if (!hadRunEntry && !hadTask)
                MessageBox.Show("F3 To Settings", productName, MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Drop Run-key entries: they would start the program twice and, because
            // we require administrator rights, show a UAC prompt at every sign-in.
            try
            {
                using RegistryKey? lm = Registry.LocalMachine.OpenSubKey(RunKeyPath, true);
                lm?.DeleteValue(productName, false);
            }
            catch
            {
                // Not elevated (unexpected): the fallback below still registers startup.
            }
            try
            {
                using RegistryKey? cu = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
                cu?.DeleteValue(productName, false);
            }
            catch
            {
                // Ignore: registration must never crash the program.
            }

            if (!RegisterLogonTask(taskName, exePath, productName))
            {
                // Could not create the task (e.g. not elevated): fall back to the
                // per-user Run key so startup still works (with a UAC prompt).
                using RegistryKey? cu = Registry.CurrentUser.OpenSubKey(RunKeyPath, true);
                cu?.SetValue(productName, $"\"{exePath}\"");
            }
        }
        catch
        {
            // Startup registration is optional; never let it crash the program.
        }
    }

    static string LogonTaskName(string productName) => $"{productName} ({Environment.UserName})";

    /// <summary>Creates/updates the sign-in task via schtasks from a UTF-16 task XML file.</summary>
    static bool RegisterLogonTask(string taskName, string exePath, string productName)
    {
        try
        {
            string user = WindowsIdentity.GetCurrent().Name;
            string workDir = Path.GetDirectoryName(exePath) ?? string.Empty;

            string xml =
                "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" +
                "<Task version=\"1.4\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">\r\n" +
                "  <RegistrationInfo>\r\n" +
                $"    <Description>Starts {EscapeXml(productName)} automatically at sign-in without a UAC prompt.</Description>\r\n" +
                "  </RegistrationInfo>\r\n" +
                "  <Triggers>\r\n" +
                "    <LogonTrigger>\r\n" +
                "      <Enabled>true</Enabled>\r\n" +
                $"      <UserId>{EscapeXml(user)}</UserId>\r\n" +
                "    </LogonTrigger>\r\n" +
                "  </Triggers>\r\n" +
                "  <Principals>\r\n" +
                "    <Principal id=\"Author\">\r\n" +
                $"      <UserId>{EscapeXml(user)}</UserId>\r\n" +
                "      <LogonType>InteractiveToken</LogonType>\r\n" +
                "      <RunLevel>HighestAvailable</RunLevel>\r\n" +
                "    </Principal>\r\n" +
                "  </Principals>\r\n" +
                "  <Settings>\r\n" +
                "    <MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>\r\n" +
                "    <DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>\r\n" +
                "    <StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>\r\n" +
                "    <AllowHardTerminate>true</AllowHardTerminate>\r\n" +
                "    <StartWhenAvailable>true</StartWhenAvailable>\r\n" +
                "    <RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>\r\n" +
                "    <IdleSettings>\r\n" +
                "      <StopOnIdleEnd>false</StopOnIdleEnd>\r\n" +
                "      <RestartOnIdle>false</RestartOnIdle>\r\n" +
                "    </IdleSettings>\r\n" +
                "    <AllowStartOnDemand>true</AllowStartOnDemand>\r\n" +
                "    <Enabled>true</Enabled>\r\n" +
                "    <Hidden>false</Hidden>\r\n" +
                "    <RunOnlyIfIdle>false</RunOnlyIfIdle>\r\n" +
                "    <WakeToRun>false</WakeToRun>\r\n" +
                "    <ExecutionTimeLimit>PT0S</ExecutionTimeLimit>\r\n" +
                "    <Priority>7</Priority>\r\n" +
                "  </Settings>\r\n" +
                "  <Actions Context=\"Author\">\r\n" +
                "    <Exec>\r\n" +
                $"      <Command>{EscapeXml(exePath)}</Command>\r\n" +
                $"      <WorkingDirectory>{EscapeXml(workDir)}</WorkingDirectory>\r\n" +
                "    </Exec>\r\n" +
                "  </Actions>\r\n" +
                "</Task>";

            string xmlPath = Path.Combine(Path.GetTempPath(), $"MouseManager-{Environment.UserName}.xml");
            File.WriteAllText(xmlPath, xml, Encoding.Unicode);

            using Process? process = Process.Start(new ProcessStartInfo
            {
                FileName = "schtasks.exe",
                Arguments = $" /Create /TN \"{taskName}\" /XML \"{xmlPath}\" /F",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            if (process == null) return false;

            bool finished = process.WaitForExit(15000);
            if (!finished)
            {
                try { process.Kill(); } catch { /* already gone */ }
                return false;
            }

            try { File.Delete(xmlPath); } catch { /* temp file cleanup is optional */ }
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Checks whether this user's logon task already exists.</summary>
    static bool LogonTaskExists(string taskName)
    {
        try
        {
            using Process? process = Process.Start(new ProcessStartInfo
            {
                FileName = "schtasks.exe",
                Arguments = $" /Query /TN \"{taskName}\"",
                CreateNoWindow = true,
                UseShellExecute = false
            });

            if (process == null) return false;
            if (!process.WaitForExit(10000))
            {
                try { process.Kill(); } catch { /* already gone */ }
                return false;
            }
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }

    static string EscapeXml(string value) => SecurityElement.Escape(value) ?? string.Empty;

    static void LoadSettings()
    {
        try
        {
            if (!File.Exists(ConfigPath))
            {
                // Migrate a settings file saved next to the executable by older versions.
                string legacyPath = Path.Combine(AppContext.BaseDirectory, "save.txt");
                if (File.Exists(legacyPath))
                {
                    Directory.CreateDirectory(ConfigDirectory);
                    File.Copy(legacyPath, ConfigPath);
                }
            }

            KeysUpdate();
        }
        catch
        {
            // Invalid/corrupted settings: keep the defaults instead of crashing.
        }
    }

    public static void KeysUpdate()
    {
        if (!File.Exists(ConfigPath)) return;

        string[] k = File.ReadAllText(ConfigPath).Split(',');
        if (k.Length < 9) return;

        if (double.TryParse(k[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double newSpeed) && double.IsFinite(newSpeed))
            speed = Math.Clamp(newSpeed, MinSpeed, MaxSpeed);

        if (TryParseKey(k[1], out Keys key)) up = key;
        if (TryParseKey(k[2], out key)) down = key;
        if (TryParseKey(k[3], out key)) right = key;
        if (TryParseKey(k[4], out key)) left = key;
        if (TryParseKey(k[5], out key)) mouseRight = key;
        if (TryParseKey(k[6], out key)) mouseLeft = key;
        if (TryParseKey(k[7], out key)) dragAndDrop = key;
        if (TryParseKey(k[8], out key)) onAndOff = key;
    }

    static bool TryParseKey(string text, out Keys key)
    {
        return Enum.TryParse(text.Trim(), out key) && key != Keys.None;
    }

    /// <summary>Reads the current settings as a CSV line: speed,up,down,right,left,rightClick,leftClick,dragDrop,onOff.</summary>
    public static string[] ReadData()
    {
        return $"{speed.ToString(CultureInfo.InvariantCulture)},{up},{down},{right},{left},{mouseRight},{mouseLeft},{dragAndDrop},{onAndOff}".Split(',');
    }

    /// <summary>Persists a settings CSV line and applies it immediately.</summary>
    public static void SaveSettings(string data)
    {
        Directory.CreateDirectory(ConfigDirectory);
        File.WriteAllText(ConfigPath, data);
        KeysUpdate();
        ShowStatusIndicator();
    }

    public static void OpenControlRoom()
    {
        if (controlRoomIsRun) return;
        controlRoomIsRun = true;
        new ControlRoom().Show();
    }

    static void CreateTrayIcon()
    {
        ContextMenuStrip menu = new();
        menu.Items.Add("Settings (F3)", null, (_, _) => OpenControlRoom());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => Application.Exit());

        trayIcon = new NotifyIcon
        {
            Icon = GetAppIcon(),
            Text = $"{Application.ProductName} {Application.ProductVersion.Split('+')[0]}",
            ContextMenuStrip = menu,
            Visible = true
        };
        trayIcon.DoubleClick += (_, _) => OpenControlRoom();
    }

    static Icon GetAppIcon()
    {
        try
        {
            Icon? icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            if (icon != null) return icon;
        }
        catch
        {
            // Fall through to the default icon below.
        }
        return SystemIcons.Application;
    }

    /// <summary>Briefly shows the ON/OFF status badge at the top of the screen (replaces the old sound).</summary>
    static void ShowStatusIndicator()
    {
        statusIndicator ??= new StatusIndicator();
        statusIndicator.ShowStatus(isRun, speed);
    }

    static void IsKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.F3)
        {
            e.Handled = true;
            OpenControlRoom();
            return;
        }

        // The program keeps working while the settings window is open; only pause
        // while the user is actually assigning a key or changing the sensitivity,
        // so those keys reach the settings input untouched.
        if (ControlRoom.IsInputFocused) return;

        if (!isRun) return;

        if (e.KeyCode == mouseRight)
        {
            e.Handled = true;
            ClickMouseRight();
        }
        else if (e.KeyCode == mouseLeft)
        {
            e.Handled = true;
            ClickMouseLeft();
        }
        else if (e.KeyCode == dragAndDrop)
        {
            e.Handled = true;
            DragMouseLeft();
        }
        else if (e.KeyCode == up)
        {
            e.Handled = true;
            if (!isUp)
            {
                isUp = true;
                StartDirectionMove(0, -1);
            }
        }
        else if (e.KeyCode == down)
        {
            e.Handled = true;
            if (!isDown)
            {
                isDown = true;
                StartDirectionMove(0, 1);
            }
        }
        else if (e.KeyCode == left)
        {
            e.Handled = true;
            if (!isLeft)
            {
                isLeft = true;
                StartDirectionMove(-1, 0);
            }
        }
        else if (e.KeyCode == right)
        {
            e.Handled = true;
            if (!isRight)
            {
                isRight = true;
                StartDirectionMove(1, 0);
            }
        }
    }

    static void IsKeyUp(object? sender, KeyEventArgs e)
    {
        // Same pause as in IsKeyDown: let the settings input receive the key,
        // but never leave a direction flag stuck.
        if (ControlRoom.IsInputFocused)
        {
            ClearDirections();
            return;
        }

        if (e.KeyCode == onAndOff)
        {
            isRun = !isRun;
            if (!isRun) ClearDirections();
            ShowStatusIndicator();
        }
        else if (e.KeyCode == up) isUp = false;
        else if (e.KeyCode == down) isDown = false;
        else if (e.KeyCode == right) isRight = false;
        else if (e.KeyCode == left) isLeft = false;
    }

    static void ClearDirections()
    {
        isUp = isDown = isLeft = isRight = false;
    }

    static void MoveTick(object? sender, EventArgs e)
    {
        if (!isRun) return;

        // Brief pause after the initial light step, so the pointer can be aimed precisely
        // before it starts moving continuously while the key is held.
        if (DateTime.UtcNow.Ticks < resumeMoveAt) return;

        double deltaX = (isRight ? speed : 0) - (isLeft ? speed : 0);
        double deltaY = (isDown ? speed : 0) - (isUp ? speed : 0);

        // Fractional sensitivities (e.g. 3.5) are accumulated so the average step stays exact.
        if (deltaX == 0) remainderX = 0;
        if (deltaY == 0) remainderY = 0;

        remainderX += deltaX;
        remainderY += deltaY;

        int stepX = (int)remainderX;
        int stepY = (int)remainderY;
        remainderX -= stepX;
        remainderY -= stepY;

        if (stepX == 0 && stepY == 0) return;

        Move(stepX, stepY);
    }

    /// <summary>One light step in the pressed direction, then a short pause before continuous movement.</summary>
    static void StartDirectionMove(int directionX, int directionY)
    {
        int nudgeX = (int)Math.Round(directionX * speed * NudgeMultiplier);
        int nudgeY = (int)Math.Round(directionY * speed * NudgeMultiplier);
        Move(nudgeX, nudgeY);
        resumeMoveAt = DateTime.UtcNow.Ticks + InitialPauseMs * TimeSpan.TicksPerMillisecond;
    }

    static void Move(int deltaX, int deltaY)
    {
        SetCursorPos(Cursor.Position.X + deltaX, Cursor.Position.Y + deltaY);
    }

    static INPUT MouseInput(uint flags)
    {
        return new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion { mi = new MOUSEINPUT { dwFlags = flags } }
        };
    }

    static void SendMouse(uint flags)
    {
        SendInput(1, new[] { MouseInput(flags) }, Marshal.SizeOf<INPUT>());
    }

    static void SendMousePair(uint downFlags, uint upFlags)
    {
        SendInput(2, new[] { MouseInput(downFlags), MouseInput(upFlags) }, Marshal.SizeOf<INPUT>());
    }

    static void ClickMouseLeft()
    {
        SendMousePair(MOUSEEVENTF_LEFTDOWN, MOUSEEVENTF_LEFTUP);
    }

    static void DragMouseLeft()
    {
        if (KeyState(VK_LBUTTON)) SendMouse(MOUSEEVENTF_LEFTUP);
        else SendMouse(MOUSEEVENTF_LEFTDOWN);
    }

    static void ClickMouseRight()
    {
        SendMousePair(MOUSEEVENTF_RIGHTDOWN, MOUSEEVENTF_RIGHTUP);
    }

    public static bool KeyState(int vKey)
    {
        return (GetAsyncKeyState(vKey) & 0x8000) != 0;
    }
}
