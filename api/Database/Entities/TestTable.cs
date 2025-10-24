using System.ComponentModel.DataAnnotations;

namespace api.Database.Entities
{
    public partial class TestTable
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
    }
}
