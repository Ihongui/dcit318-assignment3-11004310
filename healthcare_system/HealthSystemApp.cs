using System;
using System.Collections.Generic;
using System.Linq;
public class HealthSystemApp
{
    private Repository<Patient> _patientRepo = new();
    private Repository<Prescription> _prescriptionRepo = new();
    private Dictionary<int, List<Prescription>> _prescriptionMap = new();

    public void SeedData()
    {

        _patientRepo.Add(new Patient(1, "Brunella Quaye", 20, "Female"));
        _patientRepo.Add(new Patient(2, "Fabrice Ihongui", 20, "Male"));
        _patientRepo.Add(new Patient(3, "Naa Shilda Addo", 19, "Female"));


        _prescriptionRepo.Add(new Prescription(101, 1, "Paracetamol", DateTime.Now.AddDays(-3)));
        _prescriptionRepo.Add(new Prescription(102, 2, "Amoxicillin", DateTime.Now.AddDays(-2)));
        _prescriptionRepo.Add(new Prescription(103, 1, "Ibuprofen", DateTime.Now.AddDays(-1)));
        _prescriptionRepo.Add(new Prescription(104, 3, "Antacid", DateTime.Now));
        _prescriptionRepo.Add(new Prescription(105, 2, "Cough Syrup", DateTime.Now));
    }

    public void BuildPrescriptionMap()
    {
        _prescriptionMap = _prescriptionRepo
            .GetAll()
            .GroupBy(p => p.PatientId)
            .ToDictionary(group => group.Key, group => group.ToList());
    }

    public void PrintAllPatients()
    {
        Console.WriteLine("=== Patients ===");
        foreach (var patient in _patientRepo.GetAll())
        {
            Console.WriteLine(patient);
        }
    }

    public void PrintPrescriptionsForPatient(int patientId)
    {
        if (_prescriptionMap.ContainsKey(patientId))
        {
            Console.WriteLine($"\n=== Prescriptions for Patient ID {patientId} ===");
            foreach (var prescription in _prescriptionMap[patientId])
            {
                Console.WriteLine(prescription);
            }
        }
        else
        {
            Console.WriteLine($"No prescriptions found for Patient ID: {patientId}");
        }
    }
}
