using AppointmentPlanner.Application;
using AppointmentPlanner.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentPlanner.Application
{
    public class PlannerService
    {
        private readonly RoomsCsvRespository _roomsRepository;

        public PlannerService()
        {
            _roomsRepository = new RoomsCsvRespository();
        }

        public async <List<Room>> GetAllRooms()
        {
            return _roomsRepository.GetAsync();
        }
    
    
    
    }
}
