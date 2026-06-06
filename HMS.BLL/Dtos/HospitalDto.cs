using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.BLL.Dtos
{
    public class HospitalDto
    {
        public int Id { get; set; }
        [DisplayName("xestexana adi")]
        [Required(ErrorMessage = "xestexana adi bos buraxila bilmez")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "xestexana adi 3-100 simvol araliginda olmalidir")]
        public string Name { get; set; }


        public string Address { get; set; }
        [DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

    }
}
