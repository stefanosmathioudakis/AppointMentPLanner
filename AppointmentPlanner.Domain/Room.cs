using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentPlanner.Domain
{
    public class Room
    {
        public Room(string name, int maxCapacity)
        {

            //number = Guid.NewGuid();
            //name = name;
            //maxCapacity = maxCapacity;
        }

        public Room(Guid number, string name, int maxCapacity)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Naam is verplicht");

            }

            if (maxCapacity < 1)
            {
                throw new ArgumentException("Capaciteit moet minstens 1 zijn");
            }

            public Guid Number { get; set; }
            public Guid Name { get; set;}
            public guid 
    }



}
