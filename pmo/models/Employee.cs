namespace ProjectManagement.Models
{
    public class Employee
    {
        // 1. الرقم التعريفي الفريد للموظف (سيتحول لتلقائي الزيادة في قاعدة البيانات)
        public int Id { get; set; }

        // 2. اسم الموظف (تم تفعيله كنص يمنع القيم الفارغة)
        public string Name { get; set; } = string.Empty;

        // 3. عنوان السكن
        public string Address { get; set; } = string.Empty;

        // 4. عمر الموظف (رقم صحيح)
        public int Age { get; set; }

        // 5. تاريخ ووقت إنشاء الحساب (يأخذ وقت الجهاز الحالي تلقائياً عند الإضافة)
        public DateTime Created { get; set; } = DateTime.Now;
        //6. phone number
        public string phone { get; set; } = string.Empty;

        public bool IsDeleted { get; set; } = false; // القيمة الافتراضية غير محذوف

    }
}
