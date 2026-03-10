using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentPlanner.Infrastructure
{
    public class AppointsJsonRepository
    {


        public AppointsJsonRepository()
        {
            if(!File.Exists(FilePath))
            {
                File.WriteAllText(FilePath, "[]");
            }
        }
        public List<Appointment> Get()
        {

        }
    
        public void Add (Appointment appointment)
        {

        }

        public void Update(Appointment appointment)
        {

        }

        public void delete
    
    
    }

    public class Appointment
    {
    }
}
