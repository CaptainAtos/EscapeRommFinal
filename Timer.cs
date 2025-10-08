using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;


namespace EscapeRoomFinal
{
    internal class Timer
    {
        private DateTime ActiovationTime;
        private DateTime endtime;
        public Timer(int dur)
        {
            ActiovationTime = DateTime.Now;
            endtime = ActiovationTime.AddMilliseconds(dur);
        }

        public bool checkiftimerisdone() 
        {
            if(endtime < DateTime.Now)
            {
                return true;
            }
            return false;

        }
         


    }
}
