namespace HMS.BLL.Dtos
{
    public class DepartmentDto : BaseDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int HospitalId { get; set; }
        public string HospitalName { get; set; }
    }
}