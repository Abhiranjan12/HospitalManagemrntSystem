using System;
using System.Collections.Generic;
using System.Text;

namespace Hospital.Domain.Core.Entities
{
    public class Doctor
    {
        public string DoctorId { get; set; }
        public string Name { get; set; }

        public string Specialization { get; set; }

        public string ConsultationFee { get; set; }
    }
}
