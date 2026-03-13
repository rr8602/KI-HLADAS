
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace KI_HLADAS
{
	public class PLCRead : _XGTController
	{

		public int Create(String strIP)
		{

			this.Start(strIP, 100);
			return 0; 
		}

		public int Release()
		{
			this.Stop();
			return 0;
		}

		bool IsAutoMode() {		return this.GetBit(0, 0);	}	

	
		
	}
}
