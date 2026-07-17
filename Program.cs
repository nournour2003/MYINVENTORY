using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyAspProject.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// [تعديل 1]: جعلنا تأكيد الحساب false لكي يسجل الحساب الجديد فوراً بدون تفعيل بالإيميل
builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// [تعديل 2]: إضافة خيارات الـ JSON لمنع الأخطاء في الـ API بسبب علاقات الجداول
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// [تعديل 3]: إضافة UseAuthentication قبل UseAuthorization لإصلاح تتبع الصلاحيات وتوليد كوكيز تسجيل الدخول
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// [تعديل 4]: تفعيل خرائط الـ API لكي تعمل الروابط مثل api/ProductsApi
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();


// ================= زراعة حساب ورول الأدمن تلقائياً =================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<MyAspProject.Data.ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>(); // جلب مدير الصلاحيات

    // 1. إنشاء رول الأدمن إذا لم يكن موجوداً
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // 2. تحديد بيانات الأدمن الثابتة
    string adminEmail = "admin@warehous.com";
    string adminPassword = "AdminPassword12!";

    // 3. الفحص إذا كان الحساب موجوداً مسبقاً
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        var newAdmin = new MyAspProject.Data.ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var createPowerUser = await userManager.CreateAsync(newAdmin, adminPassword);
        if (createPowerUser.Succeeded)
        {
            // 4. 👇 هنا كتبنا الكود داخل الشرط: ربط حساب الأدمن برول الـ Admin نظامياً
            await userManager.AddToRoleAsync(newAdmin, "Admin");
        }
    }
}
app.Run(); // هذا هو السطر الأخير الافتراضي في ملفك
