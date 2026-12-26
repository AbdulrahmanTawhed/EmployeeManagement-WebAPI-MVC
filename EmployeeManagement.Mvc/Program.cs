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

            var n8nWebhookUrl = builder.Configuration["N8n:WebhookUrl"]
                ?? Environment.GetEnvironmentVariable("N8N_WEBHOOK_URL");

            builder.Services.AddHttpClient<ISupportChatService, SupportChatService>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);

                if (!string.IsNullOrWhiteSpace(n8nWebhookUrl)
                    && Uri.TryCreate(n8nWebhookUrl, UriKind.Absolute, out var webhookUri)
                    && (webhookUri.Scheme == Uri.UriSchemeHttp
                        || webhookUri.Scheme == Uri.UriSchemeHttps))
                {
                    client.BaseAddress = webhookUri;
                }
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