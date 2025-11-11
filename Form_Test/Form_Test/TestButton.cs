using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form_Test
{
    public class TestButton : Button
    {
        /// <summary>onの時の色</summary>
        private Color _onColor = Color.Black;

        /// <summary>offの時の色</summary>
        private Color _offColor = Color.LightPink;

        /// <summary>現在OnかOffか</summary>
        private bool _enable;

        /// <summary>Form1の参照</summary>
        private Form1 _form1;

        /// <summary>横位置</summary>
        private int _x;

        /// <summary> 縦位置</summary>
        private int _y;

        public TestButton(Form1 form1, int x, int y, Size size, string text)
        {
            _form1 = form1;
            _x = x;
            _y = y;

            
            Location = new Point(x * size.Width, y * size.Height);
            
            Size = size;
            
            Text = text;

            SetEnable(false);

            Click += ClickEvent;
        }

    
        public void SetEnable(bool on)
        {
            _enable = on;
            if (on)
            {
                BackColor = _onColor;
            }
            else
            {
                BackColor = _offColor;
            }
        }

        public void Toggle()
        {
            SetEnable(!_enable);
        }

        private void ClickEvent(object sender, EventArgs e)
        {
            _form1.GetTestButton(_x, _y)?.Toggle();
            _form1.GetTestButton(_x + 1, _y)?.Toggle();
            _form1.GetTestButton(_x - 1, _y)?.Toggle();
            _form1.GetTestButton(_x, _y + 1)?.Toggle();
            _form1.GetTestButton(_x, _y - 1)?.Toggle();
            _form1.CheckClear();

        }
        public bool IsOn => _enable;

    }
}