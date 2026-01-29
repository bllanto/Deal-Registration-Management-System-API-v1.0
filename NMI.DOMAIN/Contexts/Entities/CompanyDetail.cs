using System.ComponentModel.DataAnnotations;

namespace NMI.DOMAIN.Contexts.Entities
{
    public class CompanyDetail
    {
        public int CompanyDetailId { get; set; }
        public string? Name { get; set; }
        public int? NoOfEmployees { get; set; }
        public DateTime? YearEstablish {  get; set; }
        public string? Specialization {  get; set; }
        public DateTime? CreatedDateTime {  get; set; }
        public int? CreateId { get; set; }
        public DateTime? UpdatedDateTime { get; set; }
        public int? UpdateId { get; set; }
    }
}
