using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;


namespace EscapeRoomFinal
{
    internal class KeySpawnTimer  // Ein einfacher Timer, der beim Erstellen startet und überprüft, ob die angegebene Dauer (in Millisekunden) bereits abgelaufen ist.
    {
        private DateTime ActivationTime;
        private DateTime endTime;
        public KeySpawnTimer(int dur)
        {
            ActivationTime = DateTime.Now;
            endTime = ActivationTime.AddMilliseconds(dur);
        }

        public bool CheckIfTimerIsDone() 
        {
            if(endTime < DateTime.Now)
            {
                return true;
            }
            return false;
        }
    }
}
