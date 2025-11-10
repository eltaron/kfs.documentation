// =========================================================================
//                             USING DIRECTIVES
// =========================================================================
// استيراد المكتبات الأساسية اللازمة للمشروع
using AspnetCoreMvcFull.Data; // للوصول إلى DbContext
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;


// =========================================================================
//                             APPLICATION BUILDER
// =========================================================================
// إنشاء الـ Builder الذي سيتم استخدامه لتهيئة التطبيق وخدماته
var builder = WebApplication.CreateBuilder(args);


// =========================================================================
//                          1. CONFIGURE SERVICES (Dependency Injection)
// =========================================================================
// هذا القسم مخصص لـ "تسجيل الخدمات" التي سيحتاجها التطبيق أثناء التشغيل

// --- تهيئة الاتصال بقاعدة البيانات (DbContext) ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("لم يتم العثور على سلسلة الاتصال 'DefaultConnection' في appsettings.json");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));


// --- تهيئة نظام إدارة المستخدمين (ASP.NET Core Identity) ---
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
  // تخصيص إعدادات كلمة المرور ومتطلبات تسجيل الدخول
  options.SignIn.RequireConfirmedAccount = false;
  options.Password.RequireDigit = false;
  options.Password.RequireLowercase = false;
  options.Password.RequireUppercase = false;
  options.Password.RequireNonAlphanumeric = false;
  options.Password.RequiredLength = 4;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI(); // لتشغيل صفحات واجهة Identity الافتراضية


// --- تهيئة نظام المصادقة باستخدام الـ Cookies ---
builder.Services.ConfigureApplicationCookie(options =>
{
  // مسار صفحة تسجيل الدخول الافتراضي
  options.LoginPath = "/Account/Login";
  options.AccessDeniedPath = "/Account/AccessDenied";
  options.LogoutPath = "/Account/Logout";

  // إعدادات إضافية مثل مدة صلاحية الجلسة
  options.ExpireTimeSpan = TimeSpan.FromHours(12);
  options.SlidingExpiration = true;
});


// --- تهيئة خدمات الـ MVC والـ Hot Reload ---
var mvcBuilder = builder.Services.AddControllersWithViews();

#if DEBUG
mvcBuilder.AddRazorRuntimeCompilation();
#endif

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddRazorPages();


// =========================================================================
//                               BUILD THE APP
// =========================================================================
var app = builder.Build();

// =========== استدعاء الـ Seeder هنا ===========
using (var scope = app.Services.CreateScope())
{
  var services = scope.ServiceProvider;
  try
  {
    // استدعاء الميثود التي أنشأناها
    await DbInitializer.Initialize(services);
  }
  catch (Exception ex)
  {
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred while seeding the database.");
  }
}

// =========================================================================
//                         2. CONFIGURE HTTP PIPELINE (Middleware)
// =========================================================================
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
app.UseStaticFiles();

app.UseRouting();

// يجب المصادقة أولاً ثم التفويض
app.UseAuthentication();
app.UseAuthorization();


// =========================================================================
//                             AUTHORIZATION SETUP
// =========================================================================
// نجعل التطبيق كله يتطلب تسجيل دخول بشكل افتراضي
app.Use(async (context, next) =>
{
  // السماح فقط لصفحات معينة بالوصول بدون تسجيل دخول
  var path = context.Request.Path.Value?.ToLower();

  if (path != null &&
      !path.StartsWith("/auth") && // السماح بصفحات تسجيل الدخول والخروج
      !context.User.Identity.IsAuthenticated)
  {
    context.Response.Redirect("/Auth/Login");
    return;
  }

  await next();
});


// =========================================================================
//                            ROUTING CONFIGURATION
// =========================================================================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboards}/{action=Index}/{id?}");

// هذا السطر ضروري لتشغيل صفحات تسجيل الدخول الافتراضية لـ Identity
app.MapRazorPages();


// =========================================================================
//                                 RUN THE APP
// =========================================================================
app.Run();
