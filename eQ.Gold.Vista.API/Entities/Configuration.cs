using System.ComponentModel.DataAnnotations.Schema;

namespace eQ.Gold.Vista.API.Entities
{
    [Table("eq_configuration")]
    public class Configuration
    {
        public int id { get; set; }
        public string? key { get; set; }
        public string? value { get; set; }
    }
}