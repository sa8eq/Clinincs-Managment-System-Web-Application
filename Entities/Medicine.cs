using System;
using System.Collections.Generic;
using System.Text;

namespace CMSEntities
{
    public class Medicine
    {
        public int MedicineID { set; get; }
        public string MedicineName { set; get; } = string.Empty;
        public string? ActiveIngredient { set; get; }
        public string? Form { set; get; }
        public ICollection<PrescriptionDetail> PrescriptionDetails { get; set; } = new List<PrescriptionDetail>();
    }
}
