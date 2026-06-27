using System;
using System.Collections.Generic;

namespace Lab07.Patterns
{
    public enum ComplaintStatus { New, WarrantyVerified, Rejected, Approved }
    public enum DamageType { Minor, Major, CriticalDefect, CustomerFault }

    public class Complaint
    {
        public string ComplaintId { get; set; } = "";
        public string ProductName { get; set; } = "";
        public DateOnly PurchaseDate { get; set; }
        public DamageType Damage { get; set; }
        public decimal ProductPrice { get; set; }
        public ComplaintStatus Status { get; set; } = ComplaintStatus.New;
        public List<string> ProcessingLog { get; } = new();
    }

    public abstract class ComplaintHandler
    {
        private ComplaintHandler? _next;
        public ComplaintHandler SetNext(ComplaintHandler next)
        {
            _next = next;
            return next;
        }
        public virtual void Handle(Complaint complaint)
        {
            _next?.Handle(complaint);
        }
    }

    public class WarrantyCheckHandler : ComplaintHandler
    {
        public override void Handle(Complaint complaint)
        {
            var mies = (DateOnly.FromDateTime(DateTime.Today).DayNumber - complaint.PurchaseDate.DayNumber) / 30;
            if (mies > 24)
            {
                complaint.Status = ComplaintStatus.Rejected;
                complaint.ProcessingLog.Add($"[Gwarancja] ODRZUCONO - {mies} mies.");
                return;
            }
            complaint.Status = ComplaintStatus.WarrantyVerified;
            complaint.ProcessingLog.Add($"[Gwarancja] OK - {mies} mies.");
            base.Handle(complaint);
        }
    }

    public class DamageAssessmentHandler : ComplaintHandler
    {
        public override void Handle(Complaint complaint)
        {
            if (complaint.Damage == DamageType.CustomerFault)
            {
                complaint.Status = ComplaintStatus.Rejected;
                complaint.ProcessingLog.Add("[Uszkodzenia] ODRZUCNO - wina klienta.");
                return;
            }
            complaint.ProcessingLog.Add("[Uszkodzenia] OK - wada fabryczna.");
            base.Handle(complaint);
        }
    }

    public class RefundApprovalHandler : ComplaintHandler
    {
        public override void Handle(Complaint complaint)
        {
            if (complaint.ProductPrice > 2000)
                complaint.ProcessingLog.Add("[Zwrot] WYMAGA zatwierdzenia managera (cena > 2000).");
            else
                complaint.Status = ComplaintStatus.Approved;
            
            complaint.ProcessingLog.Add("[Zwrot] Przetworzono.");
            base.Handle(complaint);
        }
    }
}
