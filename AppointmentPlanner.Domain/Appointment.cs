using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentPlanner.Domain
{

    
    public  class Appointment (string title, DateTime startTime, DateTime endTime, int participantsCount)
    {

        
    
        public string Title { get; set; }

        public DateTime StartTime { get; private set; }

        public DateTime EndTime { get; private set; }

        public int ParticipantsCount { get; private set; }
        
        public Room Room { get; private set; }

        public TimeSpan Duration
        {
            get
            {
                return EndTime - StartTime;
            }

           

        }
    
    }
}
