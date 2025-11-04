using System.ComponentModel.DataAnnotations;

namespace CuttingPortalMVC.Models
{
    public class AddManualIncidentViewModel
    {

        [Required]
        [Display(Name = "رقم التذكرة")]
        public int Incident_ID { get; set; }

        [Required]
        [Display(Name = "مفتاح عنصر الشبكة")]
        public int Network_Element_Key { get; set; }

        [Required]
        [Display(Name = "مفتاح نوع المشكلة")]
        public int Cutting_Down_Problem_Type_Key { get; set; }

        [Required]
        [Display(Name = "تاريخ الإنشاء الفعلي")]
        public DateTime ActualCreatetDate { get; set; }

        [Display(Name = "مخطط؟")]
        public bool IsPlanned { get; set; } = false;

        [Display(Name = "نشط حالياً؟")]
        public bool IsActive { get; set; } = true;


    }
}
