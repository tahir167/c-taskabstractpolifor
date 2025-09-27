using goodproject;

DoctorService doctorService = new();
Doctors[] doctors = doctorService.GetAll();
//foreach (var doctor in doctors)
//{
//    string result = $"{doctor.FullName} {doctor.Age} {doctor.Email} {doctor.Address}";
//    Console.WriteLine(result);
//}
//Console.WriteLine("search daxil edin");
//string str =Console.ReadLine();
//Doctors[] response = doctorService.SearchByFullName(doctors, str);
//foreach (var doctor in response)
//{
//    string result = $"{doctor.FullName} {doctor.Age} {doctor.Email} {doctor.Address}";
//    Console.WriteLine(result);
//}
int result = doctorService.GetAverageByAge(doctors);
Console.WriteLine(result);