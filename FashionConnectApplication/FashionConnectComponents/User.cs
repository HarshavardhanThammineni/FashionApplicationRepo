using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FashionConnectComponents
{
    public class User
    {
        //Unique primary key identifier for the user. Auto-incremented by the database.
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] 
        public int UserId { get; set; }

        //User's email address used for login and notifications.
        //Must be unique and formatted correctly.
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage= "Invalid email address format.")]
        [StringLength(100,ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; }=string.Empty;

        //Contact phone number for login purpose
        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(15, ErrorMessage = "Phone number cannot exceed 15 characters.")]
        public string PhoneNumber { get; set; } = string.Empty;

        //Cryptographic hash of the user's password.
        [Required]
        [MinLength(8,ErrorMessage ="Password minimum length should be 8 characters")]
        [MaxLength(255)]
        public string PasswordHash { get; set; }=string.Empty;

        //Foreign Key pointing to Role assigned to this user.
        [Required(ErrorMessage = "Role selection is required.")]
        [ForeignKey(nameof(Role))]
        public int RoleId { get; set; }

        //Account status flag. Set to true if the account is active, false if suspended/disabled.
        public bool IsActive { get; set; } = true;

        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow; // Generates the current date and time

        // One user has only one role
        //Navigation Property representing the associated entity
        public Role? Role { get; set; }
    }
}
