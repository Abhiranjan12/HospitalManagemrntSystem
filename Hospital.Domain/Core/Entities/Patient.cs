using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Domain.Core.Entities
{
    public class Patient
    {
        public string PatientId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Condition { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string DoctorId { get; set; }


    }
}
