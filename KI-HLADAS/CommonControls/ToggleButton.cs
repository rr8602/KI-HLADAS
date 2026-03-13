using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{
	internal class ToggleButton : Button
	{
		private Color originalBackColor;
		private bool isPressed = false;
		private bool isToggled;

		private bool _bCenter = true;
		public bool IsToggled
		{
			get => isToggled;
			set
			{
				isToggled = value;
				UpdateAppearance();
			}
		}


		public Color ToggleBackColor { get; set; } = Color.LightGreen;
		public Color NormalBackColor { get; set; } = Color.LightGray;
		public Color ToggleForeColor { get; set; } = Color.Black;
		public Color NormalForeColor { get; set; } = Color.Black;


		public uint BorderSize { get; set; } = 1;
		public Color BorderColor { get; set; } = Color.Black;
		public bool GetCheck() { return isToggled; }
		public void SetCheck(bool bToggle)
		{
			isToggled = bToggle;
			if (bToggle) ToggleForeColor = Color.White;
			else ToggleForeColor = Color.Black;

			UpdateAppearance();
		}
		public void SetCenter(bool bCenter) { _bCenter = bCenter; }


		public ToggleButton()
		{
			this.FlatStyle = FlatStyle.Flat;
			this.FlatAppearance.BorderSize = (int)BorderSize;
			this.FlatAppearance.BorderColor = BorderColor;

			this.BackColor = NormalBackColor;
			this.ForeColor = NormalForeColor;
			this.Click += (s, e) => Toggle();

			this.SetStyle(ControlStyles.AllPaintingInWmPaint |
			  ControlStyles.UserPaint |
			  ControlStyles.OptimizedDoubleBuffer |
			  ControlStyles.ResizeRedraw |
			  ControlStyles.SupportsTransparentBackColor, true);
			this.BackColor = Color.Transparent;
		}

		public void Toggle()
		{
			IsToggled = !IsToggled;
		}

		private void UpdateAppearance()
		{
			if (isToggled)
			{
				this.BackColor = ToggleBackColor;
				this.ForeColor = ToggleForeColor;

			}
			else
			{
				this.BackColor = NormalBackColor;
				this.ForeColor = NormalForeColor;
			}
			originalBackColor = this.BackColor;
		}

		protected override void OnPaint(PaintEventArgs pevent)
		{
			//base.OnPaint(pevent);
			// 배경, 테두리 등은 그대로 그리되
			base.OnPaintBackground(pevent);


			Color backColor =  this.BackColor;
			Color foreColor =  this.ForeColor;

			using (SolidBrush brush = new SolidBrush(backColor))
			{
				pevent.Graphics.FillRectangle(brush, this.ClientRectangle);
			}

			using (Pen pen = new Pen(this.FlatAppearance.BorderColor, this.FlatAppearance.BorderSize))
			{
				pevent.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
			}

			Rectangle textRect = this.ClientRectangle;
			if (isPressed && this.Enabled)
				textRect.Offset(0, 2);
			if (_bCenter)
			{
				TextRenderer.DrawText(
					pevent.Graphics,
					this.Text,
					this.Font,
					textRect,
					foreColor,
					TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
				);
			}
			else
			{
				TextRenderer.DrawText(
					pevent.Graphics,
					this.Text,
					this.Font,
					textRect,
					foreColor,
					TextFormatFlags.Left | TextFormatFlags.VerticalCenter
				);

			}



		}
		protected override void OnMouseDown(MouseEventArgs mevent)
		{
			base.OnMouseDown(mevent);
			isPressed = true;
			this.Invalidate();  // 다시 그리기 요청
		}

		protected override void OnMouseUp(MouseEventArgs mevent)
		{
			base.OnMouseUp(mevent);
			isPressed = false;
			this.Invalidate();
		}
		protected override void OnMouseEnter(EventArgs e)
		{

			{
				originalBackColor = this.BackColor;
				this.BackColor = LightenColor(this.ToggleBackColor, 0.2f); // 20% 밝게

			}
			base.OnMouseEnter(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{


			{
				this.BackColor = originalBackColor;
			}

			base.OnMouseLeave(e);
		}

		/// <summary>
		/// 지정된 색을 밝게 만듭니다.
		/// </summary>
		private Color LightenColor(Color color, float amount)
		{
			int r = (int)(color.R + (255 - color.R) * amount);
			int g = (int)(color.G + (255 - color.G) * amount);
			int b = (int)(color.B + (255 - color.B) * amount);
			return Color.FromArgb(r, g, b);
		}
	}
}
