using System.ComponentModel.DataAnnotations;

namespace ZooRealWebsiteProject.Models
{
    public class PersonDTO
    {
		public PersonDTO()
		{

		}
		public PersonDTO(string email, string password)
		{
			Email = email;
			Password = password;
		}

		[Required(ErrorMessage = "Fill in the address"), EmailAddress(ErrorMessage = "Email is wrongly typed")]
		public string Email { get; set; }
		[Required(ErrorMessage = "Fill in the password"), MinLength(7, ErrorMessage = "Min length must be 7"), DataType(DataType.Password)]
		public string Password { get; set; }
        public bool IsPasswordChangeRequired { get; set; }

    }
}
