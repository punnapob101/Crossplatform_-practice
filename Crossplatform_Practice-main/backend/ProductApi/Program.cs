using Microsoft.EntityFrameworkCore;
using ProductApi.Data;
using ProductApi.Services;

var builder = WebApplication.CreateBuilder(args);

// บังคับให้ฟังเฉพาะ HTTP บน localhost:5000 เท่านั้น (ไม่ใช้ HTTPS เลย)
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000); // HTTP เท่านั้น ไม่เรียก UseHttps()
});

// เพิ่ม services เข้า container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ต้องเพิ่มไฟล์ config ก่อน ถึงจะอ่านค่าจากมันได้
builder.Configuration.AddJsonFile("appsettings.Database.json", optional: true, reloadOnChange: true);

// อ่านค่าจาก appsettings.json ว่าจะใช้ Database หรือ In-memory
var useDatabase = builder.Configuration.GetValue<bool>("UseDatabase");

if (useDatabase)
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    builder.Services.AddScoped<IProductService, ProductDbService>();

    // ➡️ 1. เพิ่มบรรทัดนี้เพื่อลงทะเบียน UserService สำหรับระบบ Database จริง
    builder.Services.AddScoped<IUserService, UserService>();
}
else
{
    builder.Services.AddSingleton<IProductService, ProductService>();

    // ⚠️ ข้อควรระวังในกรณีไม่ได้ใช้ Database (useDatabase = false):
    // ถ้าในอนาคตคุณปรับ UseDatabase เป็น false ตัวระบบจะหา IUserService สำหรับเวอร์ชัน In-memory ไม่เจอ 
    // หากต้องการทดสอบแบบไม่ต่อ Database คุณอาจต้องสร้างคลาส "InMemoryUserService" ขึ้นมาอีกตัว 
    // แล้วมาลงทะเบียนไว้ตรงนี้ เช่น: builder.Services.AddSingleton<IUserService, InMemoryUserService>();
}

// ตั้งค่า CORS เพื่อให้ Angular (ปกติรันที่ http://localhost:4200) เรียก API นี้ได้
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngularApp");
app.UseAuthorization();
app.MapControllers();
app.Run();