using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KI_HLADAS
{
	public class VirtualData
	{
		public bool bWheelBaseMoveEnd { get; set; } = false;

		public bool bCarIn { get; set; } = false;
		public bool bCarOut { get; set; } = false;

		public bool m_bExitStep { get; set; } = false;


		public bool bStartButton { get; set; } = false;

		public bool bHomePosition { get; set; } = false;
		public bool bReadyPosition { get; set; } = false;
		public bool bEnterPosition { get; set; } = false;
		public bool bTestPosition { get; set; } = false;
		public bool bExitPosition { get; set; } = false;

		public bool bEmergency { get; set; } = false;
		public bool bMotorFault { get; set; } = false;

		public bool bSafetyStop { get; set; } = false;
		public bool bManualMode { get; set; } = false;


		public void InitData()
		{
			bWheelBaseMoveEnd = false;	

			bCarIn = false;	
			bCarOut = false;
			m_bExitStep = false;


			bEmergency = false;
			bMotorFault = false;
			bSafetyStop = false;
			bManualMode = false;


            bStartButton = false;

			bHomePosition = false;

			bReadyPosition = false;
			bEnterPosition = false;
			bTestPosition = false;
			bExitPosition = false;
		}
	}
}
