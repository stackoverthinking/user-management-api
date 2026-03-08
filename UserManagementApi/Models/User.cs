using System.ComponentModel.DataAnnotations;

namespace UserManagementApi.Models
{
    public class User
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public required string Name { get; set; }

        [Phone]
        public string? ContactNo { get; set; }

    }
}
