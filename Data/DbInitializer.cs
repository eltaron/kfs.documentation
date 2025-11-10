using AspnetCoreMvcFull.Data;
using Microsoft.AspNetCore.Identity;

public static class DbInitializer
{
    public static async Task Initialize(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // -- 1. إنشاء الأدوار (Roles) --
        string[] roleNames = { "Admin", "HRManager", "Employee" };
        foreach (var roleName in roleNames)
        {
            var roleExist = await roleManager.RoleExistsAsync(roleName);
            if (!roleExist)
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // -- 2. إنشاء مستخدم الـ Admin الأولي --
        var adminUser = await userManager.FindByEmailAsync("admin@admin.com");
        if (adminUser == null)
        {
            var newAdmin = new IdentityUser
            {
                UserName = "admin", // اسم المستخدم للدخول
                Email = "admin@admin.com",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(newAdmin, "Admin@123"); // استخدم كلمة مرور قوية هنا
            if (result.Succeeded)
            {
                // ربط المستخدم بدور الـ Admin
                await userManager.AddToRoleAsync(newAdmin, "Admin");
            }
        }
    }
}
