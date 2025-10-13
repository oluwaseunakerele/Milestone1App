using System.ComponentModel.DataAnnotations;

namespace LoginRegistrationApp.Models
{
    public class GroupViewModel
    {
        public bool IsSelected { get; set; }
        public string GroupName { get; set; }
    }

    public class RegisterViewModel
    {
        [Required, StringLength(50)]
        public string Username { get; set; }
        [Required, StringLength(20), DataType(DataType.Password)]
        public string Password { get; set; }
        public List<GroupViewModel> Groups { get; set; }

        public RegisterViewModel() 
        {
            Username = "";
            Password = "";
            Groups =
            [
                new GroupViewModel { GroupName = "Admin", IsSelected = false },
                new GroupViewModel { GroupName = "Users", IsSelected = false },
                new GroupViewModel { GroupName = "Students", IsSelected = false }
            ];
        }
    }
}
