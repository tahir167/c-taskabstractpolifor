using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;

namespace goodproject
{
    internal class DoctorService
    {
        public Doctors[] GetAll()
        {
            Doctors doctor1 = new()
            {
                FullName = "mahir",
                Age = 44,
                Email = "mmm@gmail.com",
                Address = "Baku"
            };
            Doctors doctor2 = new()
            {
                FullName = "zakir",
                Age = 34,
                Email = "zzz@gmail.com",
                Address = "zerdab"
            };

            Doctors doctor3 = new()
            {
                FullName = "tahir",
                Age = 25,
                Email = "ttt@gmail.com",
                Address = "qebele"
            };
            Doctors doctor4 = new()
            {
                FullName = "vahid",
                Age = 22,
                Email = "vvv@gmail.com",
                Address = "bilesuvar"
            };
            Doctors[] doctors = [doctor1, doctor2, doctor3, doctor4];
            return doctors;
        }
        public Doctors[] SearchByFullName(Doctors[] doctors, string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return doctors;
            return Array.FindAll(doctors,d=>d.FullName.Contains(searchText, StringComparison.OrdinalIgnoreCase));

}
        public int GetAverageByAge(Doctors[] doctors) {
            int sumOfAges = 0;
            foreach(var item in doctors)
            {
                sumOfAges+= item.Age;
            }
            return sumOfAges / doctors.Length;
                }
    }
}
