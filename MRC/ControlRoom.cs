using System.Globalization;

namespace MRC
{
    public partial class ControlRoom : Form
    {
        const int VK_RCONTROL = 0xA3;
        const int VK_LCONTROL = 0xA2;
        const int VK_RSHIFT = 0xA1;
        const int VK_LSHIFT = 0xA0;
        const int VK_RALT = 0xA5;
        const int VK_LALT = 0xA4;

        public ControlRoom()
        {
            InitializeComponent();
        }

        /// <summary>
        /// True while the settings window is the active window and focus is on one of
        /// the key/sensitivity inputs — the global hook must not consume those keys.
        /// The program itself keeps running while the window is open.
        /// </summary>
        public static bool IsInputFocused
        {
            get
            {
                if (Form.ActiveForm is not ControlRoom room) return false;

                return room.speedBox.Focused || room.upBox.Focused || room.downBox.Focused
                    || room.rightBox.Focused || room.leftBox.Focused || room.rightClickBox.Focused
                    || room.leftClickBox.Focused || room.dragBox.Focused || room.toggleBox.Focused;
            }
        }

        private void ControlRoom_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.controlRoomIsRun = false;
        }

        private void ControlRoom_Load(object sender, EventArgs e)
        {
            Text = $"Control Room v{Application.ProductVersion.Split('+')[0]}";

            string[] d = Program.ReadData();

            if (!double.TryParse(d[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double savedSpeed) || !double.IsFinite(savedSpeed))
                savedSpeed = 3.5;
            speedBox.Value = (decimal)Math.Clamp(savedSpeed, (double)speedBox.Minimum, (double)speedBox.Maximum);

            upBox.Text = d[1];
            downBox.Text = d[2];
            rightBox.Text = d[3];
            leftBox.Text = d[4];
            rightClickBox.Text = d[5];
            leftClickBox.Text = d[6];
            dragBox.Text = d[7];
            toggleBox.Text = d[8];
        }

        private void keyBox_KeyDown(object sender, KeyEventArgs e)
        {
            TextBox box = (TextBox)sender;

            if (Program.KeyState(VK_LCONTROL)) box.Text = "LControlKey";
            else if (Program.KeyState(VK_RCONTROL)) box.Text = "RControlKey";
            else if (Program.KeyState(VK_RSHIFT)) box.Text = "RShiftKey";
            else if (Program.KeyState(VK_LSHIFT)) box.Text = "LShiftKey";
            else if (Program.KeyState(VK_RALT)) box.Text = "RMenu";
            else if (Program.KeyState(VK_LALT)) box.Text = "LMenu";
            else box.Text = e.KeyCode.ToString();

            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private bool ValidateKeys()
        {
            TextBox[] boxes = { upBox, downBox, rightBox, leftBox, rightClickBox, leftClickBox, dragBox, toggleBox };
            Keys[] keys = new Keys[boxes.Length];

            for (int i = 0; i < boxes.Length; i++)
            {
                if (!Enum.TryParse(boxes[i].Text, out keys[i]) || keys[i] == Keys.None)
                {
                    MessageBox.Show($"\"{boxes[i].Text}\" is not a valid key.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                if (keys[i] == Keys.F3)
                {
                    MessageBox.Show("F3 is reserved for opening the Settings window.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            if (keys.Distinct().Count() != keys.Length)
            {
                MessageBox.Show("Each action must use a different key.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (!ValidateKeys()) return;

            string data = $"{speedBox.Value.ToString(CultureInfo.InvariantCulture)},{upBox.Text},{downBox.Text},{rightBox.Text},{leftBox.Text},{rightClickBox.Text},{leftClickBox.Text},{dragBox.Text},{toggleBox.Text}";

            try
            {
                Program.SaveSettings(data);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not save settings:{Environment.NewLine}{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
