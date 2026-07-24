using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FashionConnectComponents
{
    public class Role
    {
        // Unique primary key identifier for the role. Auto-incremented by the database.
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Role name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Role name must be between 2 and 50 characters.")]
        public string RoleName { get; set; } = string.Empty;

        // Navigation Property: One Role has many Users
        public ICollection<User> Users { get; set; } = new List<User>();


    }
}
