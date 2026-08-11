using EmployeeManagement.Mvc.Services;

namespace EmployeeManagement.Mvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddSession();

            var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
                ?? "https://localhost:7123/";

            builder.Services.AddHttpClient<IEmployeeApiService, EmployeeApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            });

            builder.Services.AddHttpClient<IDepartmentApiService, DepartmentApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            });

            builder.Services.AddHttpClient<IProjectApiService, ProjectApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            });

            builder.Services.AddHttpClient<IEmployeeProjectApiService, EmployeeProjectApiService>(client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl);
            });

            var n8nWebhookUrl = "https://abdulrahmantawhed.app.n8n.cloud/webhook/support-chat";

            builder.Services.AddHttpClient<ISupportChatService, SupportChatService>(client =>
            {
                client.BaseAddress = new Uri(n8nWebhookUrl);
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}