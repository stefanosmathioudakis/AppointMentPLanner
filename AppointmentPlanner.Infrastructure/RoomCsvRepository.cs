using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppointmentPlanner.Infrastructure
{
    public class RoomCsvRepository
    {
        private const string FilePath = "rooms.csv";

        public RoomCsvRepository()
        {
            if (!File.Exists(FilePath))
            {
                File.WriteAllText(FilePath, "Number,Name,MaxCapacity\n");
            }
        }

        public async Task<List<Room>> GetAsync()
        {
            var lines = await File.ReadAllLinesAsync(FilePath);
            var rooms = new List<Room>();

            foreach (var line in lines.Skip(1)) // skip header
            {
                var parts = line.Split(',');

                var room = new Room
                {
                    Number = int.Parse(parts[0]),
                    Name = parts[1],
                    MaxCapacity = int.Parse(parts[2])
                };

                rooms.Add(room);
            }

            return rooms;
        }
    }
}