using System.ComponentModel.DataAnnotations;

namespace CustomerWebSite.ViewModels
{
	public class ContactViewModel : IValidatableObject
	{
		[Display(Name="姓名")]
		//後端的驗證，才是真的驗證
		[Required(ErrorMessage ="姓名欄位不可空白")]
		[StringLength(maximumLength:8, MinimumLength = 3, ErrorMessage ="姓名至少需要3字元")]
		public string Name { get; set; }

		[EmailAddress(ErrorMessage = "電子郵件格式錯誤")]
		[Display(Name = "電子郵件")]
		public string? Email { get; set; }
		
		[Display(Name = "聯絡電話")]
		public string? Phone { get; set; }

		public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
		{
			if (string.IsNullOrEmpty(Email) && string.IsNullOrEmpty(Phone))
			{
				//傳回可列舉結果，要使用yield
				yield return new ValidationResult("電子郵件與聯絡電話，至少填其一"); //, new string[] { "Email", "Phone" }
			}
		}
	}
}