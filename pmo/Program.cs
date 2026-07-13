using Microsoft.EntityFrameworkCore;
using ProjectManagement.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. تفعيل نظام الـ Controllers لاستقبال طلبات موقع أنجولار
builder.Services.AddControllers();

// 2. ربط المشروع بقاعدة بيانات الـ SQL Server (هذا هو السطر البديل الصحيح)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. تفعيل نظام واجهة الاختبار الحديثة للمشروع
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. تشغيل واجهة السواجر الرسومية في المتصفح أثناء التطوير
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// 5. ربط المسارات البرمجية
app.MapControllers();

app.Run();
