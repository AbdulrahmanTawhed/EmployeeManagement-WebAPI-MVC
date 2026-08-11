namespace EmployeeManagement.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();

            // بتضيف الخدمة اللي بتفحص الـ Endpoints وتجهزها لصفحة Swagger
            builder.Services.AddEndpointsApiExplorer();

            // بتولد وثيقة الـ Swagger (OpenAPI) نفسها
            builder.Services.AddSwaggerGen();

            // CORS: بتسمح للـ MVC (شغال على بورت مختلف) يكلم الـ API
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowMvcClient", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            // بنفعّل صفحة Swagger في وضع التطوير بس (مش في الإنتاج)
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();       // بيولّد ملف swagger.json
                app.UseSwaggerUI();     // بيعرض الواجهة التفاعلية على /swagger
            }

            app.UseHttpsRedirection();

            // لازم UseCors قبل UseAuthorization وقبل MapControllers
            app.UseCors("AllowMvcClient");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
