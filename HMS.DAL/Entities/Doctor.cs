using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.DAL.Entities
{
    public class Doctor : BaseEntity
    {
        public string Name { get; set; }

        public string surname { get; set; }
       public int DepartmentId { get; set; }
        public Department Department { get; set; }
        
    }
}
