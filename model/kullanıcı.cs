using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AynısıEvde.model
{
    [Index(nameof(username), IsUnique = true)]
    [Index(nameof(email), IsUnique = true)]
    public class kullanıcı
    {
        [Key]
        public int user_id { get; set; }
        
        [Required(ErrorMessage = "kullanıcı adı zorunludur.")]
        [StringLength(100)]
        public string username { get; set; }
        [Required (ErrorMessage ="şifre zorunludur.")]
        [StringLength(200)]
        public string password { get; set; }
        [Required]
        [StringLength(100)]
        public string privilege_level { get; set; } = "user";

        [Required(ErrorMessage = "mail zorunludur.")]
        public string email { get; set; }


    }
}
