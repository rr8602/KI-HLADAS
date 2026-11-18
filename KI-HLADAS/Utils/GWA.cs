using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{

	static class GWA
	{

		[StructLayout(LayoutKind.Sequential)]
		public struct COPYDATASTRUCT
		{
			public IntPtr dwData;
			public int cbData;
			[MarshalAs(UnmanagedType.LPStr)]
			public string lpData;
		}
		[StructLayout(LayoutKind.Sequential)]
		public struct RECT
		{
			public int nLeft;
			public int nTop;
			public int nRight;	
			public int nBottom;
		}


		[System.Runtime.InteropServices.DllImport("user32.dll")]
		public static extern bool ReleaseCapture();
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, uint wParam, ref COPYDATASTRUCT lParam);

		[DllImport("user32")]
		public static extern IntPtr FindWindow(String lpClassName, String lpWindowName);

		[DllImport("user32.dll")]
		public static extern IntPtr FindWindowEx(IntPtr hWnd1, int Hwnd2, string lpClassName, string lpWindowName);


		[DllImport("user32.dll")]
		private static extern bool MoveWindow(IntPtr hWnd, int x, int y, uint nWidth, uint nHeight, bool bRepaint);

		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr PostMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);


        [DllImport("user32")]
		public static extern int GetClientRect(IntPtr hWnd, ref RECT lpRect);

		public static String strName = "";


        public static void CaptureScreenAreaToPictureBox(PictureBox pictureBox, Rectangle area)
        {
            Bitmap bmp = new Bitmap(area.Width, area.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(area.X, area.Y, 0, 0, area.Size);
            }

            if (pictureBox.Image != null)
                pictureBox.Image.Dispose();

            pictureBox.Image = bmp;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
        }


        public static void CaptureFormToPictureBox(PictureBox pictureBox, Form form)
        {
            Rectangle bounds = form.Bounds; // 폼의 스크린 좌표와 크기 가져오기
            Bitmap bmp = new Bitmap(bounds.Width, bounds.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bounds.Size);
            }

            if (pictureBox.Image != null)
                pictureBox.Image.Dispose();

            pictureBox.Image = bmp;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
        }


        public static void STM(String strMsg)
		{
			if (strMsg == null) return;

			COPYDATASTRUCT cds;
			IntPtr hWnd = FindWindow(null, "MessageView");
			if (hWnd != IntPtr.Zero)
			{
				cds.dwData = (IntPtr)Constants.COPY_MSG_DATA;
				cds.cbData = strMsg.Length + 1;
				cds.lpData = strMsg;
				SendMessage(hWnd, Constants.WM_COPYDATA, 0, ref cds);
			}
		}
		public static void MW(IntPtr hWnd, int X, int Y, uint nWidth, uint nHeight, bool bRepaint = true)
		{
			MoveWindow(hWnd, X, Y, nWidth, nHeight, bRepaint);
		}
        //public static void SendMsg(IntPtr hWnd, uint Msg, uint wParam, uint lParam)
        //{
        //	SendMessage(hWnd, Msg, wParam, lParam);
        //}

        const uint WM_CLOSE = 0x0010;

        [DllImport("user32.dll")]
        static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        public static void CloseRegVehicle()
        {
            IntPtr hWnd = FindWindow(null, "KI-RegVehicle");
            if (hWnd != IntPtr.Zero)
            {
                PostMessage(hWnd, (int)WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            }
        }
    }
}
