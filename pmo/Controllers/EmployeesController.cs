using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pmo.Data;
using pmo.Models.Dtos;
using pmo.Models.Entities;

namespace ProjectManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. جلب الموظفين (GET): تم التعديل ليجلب فقط الموظفين غير المحذوفين ناعماً
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployee()
        {
            return await _context.Employees.Where(e => !e.IsDeleted).ToListAsync();
        }

        // 2. جلب موظف محدد بـ الـ ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployee(int id)
        {
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

            if (employee == null)
            {
                return NotFound("الموظف غير موجود أو تم حذفه.");
            }

            return employee;
        }

        // 3. تعديل بيانات موظف (PUT): تم التعديل ليستقبل الـ DTO لحمايته ويمنع الحروف بالهاتف والصفر بالعمر
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployee(int id, CreateEmployeeDto dto)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null || employee.IsDeleted)
            {
                return NotFound("الموظف غير موجود للتعديل.");
            }

            // تحديث البيانات الجديدة فوق القديمة
            employee.Name = dto.Name;
            employee.Address = dto.Address;
            employee.Age = dto.Age;
            employee.phone = dto.Phone; // تم تعديل اسم المتغير ليطابق كلاسك المكتوب بـ p صغيرة

            _context.Entry(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 4. إضافة موظف جديد (POST): تم التعديل ليختفي الـ ID والتاريخ من المتصفح ويحميه الـ DTO
        [HttpPost]
        public async Task<ActionResult<Employee>> PostEmployee(CreateEmployeeDto dto)
        {
            // تحويل البيانات القادمة من الـ DTO إلى كلاس الموظف الحقيقي للحفظ
            var employee = new Employee
            {
                Name = dto.Name,
                Address = dto.Address,
                Age = dto.Age,
                phone = dto.Phone,
                Created = DateTime.Now, // السيرفر يختم الوقت بنفسه هنا تلقائياً
                IsDeleted = false
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEmployee", new { id = employee.Id }, employee);
        }

        // 5. الحذف الناعم (DELETE): تم التعديل كلياً ليعمل Soft Delete بدلاً من مسح البيانات
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null || employee.IsDeleted)
            {
                return NotFound("الموظف غير موجود بالفعل أو تم حذفه مسبقاً.");
            }

            // تغيير الحالة فقط دون حذف السجل من الهارد ديسك
            employee.IsDeleted = true;

            await _context.SaveChangesAsync();
            return NoContent(); // تم الحذف الناعم بنجاح
        }
    }
}
