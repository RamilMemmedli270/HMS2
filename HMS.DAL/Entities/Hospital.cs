using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.DAL.Entities
{
    public class Hospital : BaseEntity
    {
        public string Name { get; set; }


        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public ICollection<Department> Departments { get; set; }
    }
}
