using System.ComponentModel.DataAnnotations;

namespace KMC_Ticket.ViewModels
{
    public class loginViewModel
    {

        [Required]
        
        public string UserName  { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
