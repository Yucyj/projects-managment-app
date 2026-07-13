using System.ComponentModel.DataAnnotations;

namespace ProjectManagement.Models
{
    public class CreateEmployeeDto
    {
        [Required(ErrorMessage = "الاسم مطلوب")]
        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        // تحديد أن العمر يجب أن يكون بين 18 و 60 سنة مثلاً لمنع الصفر والسالب
        [Range(18, 60, ErrorMessage = "يجب أن يكون العمر بين 18 و 60 سنة")]
        public int Age { get; set; }

        // استخدام الـ Regular Expression للتأكد أن الهاتف يحتوي على أرقام فقط
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "رقم الهاتف يجب أن يحتوي على أرقام فقط")]
        public string Phone { get; set; } = string.Empty;
    }
}
