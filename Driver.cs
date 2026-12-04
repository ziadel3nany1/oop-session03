using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    class Driver
    {
        public string Name { get; set; }
        public int Id { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int id, string name, string phoneNumber)
        {
            Name = name;
            Id = id;
            PhoneNumber = phoneNumber;
        }
    }
}
