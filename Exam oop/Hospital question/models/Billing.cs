using Exam_oop.Hospital_question.Interfaces;
using Exam_oop.Hospital_question.models;
using Exam_oop.Hospital_question.Utilities;

namespace Exam_oop.Hospital_question.Models;

/// Handles billing operations for patients.
public class Billing : IBillable
{
    public string BillId { get; private set; }
    public string PatientId { get; private set; }
    public List<(BillItemType Type, string Description, decimal Amount)> Items { get; private set; }

    public Billing(Patient patient)
    {
        BillId = Utility.GenerateId("BILL");
        PatientId = patient.Id;
        Items = new List<(BillItemType, string, decimal)>();

        Utility.RecordAction($"Billing created for patient {PatientId} ({BillId})");
    }

    public Billing(string patientId)
    {
        BillId = Utility.GenerateId("BILL");
        PatientId = patientId;
        Items = new List<(BillItemType, string, decimal)>();

        Utility.RecordAction($"Billing created for patient {PatientId} ({BillId})");
    }

    public void AddItem(BillItemType type, string description, decimal amount)
    {
        Items.Add((type, description, amount));
        Utility.RecordAction($"Item added to bill {BillId}: {description} - {Utility.FormatCurrency(amount)}");
    }

    public decimal CalculateBill()
    {
        return Items.Sum(i => i.Amount);
    }

    public void PrintInvoice()
    {
        Utility.Title($"Invoice for Patient {PatientId} - Bill {BillId}");
        foreach (var item in Items)
        {
            Console.WriteLine($"{item.Type,-15} | {item.Description,-30} | {Utility.FormatCurrency(item.Amount)}");
        }

        Utility.PrintSeparator();
        Console.WriteLine($"Total: {Utility.FormatCurrency(CalculateBill())}");
        Utility.PrintSeparator();
    }

    public static implicit operator decimal(Billing bill)
    {
        return bill.CalculateBill();
    }
}
