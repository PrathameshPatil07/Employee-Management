
using Employee_DAL.Data;
using Employee_Task_Api.BLL.Services.Implementation;
using Employee_Task_Api.BLL.Services.Interface;
using Employee_Task_Api.DAL.Repository.Implementation;
using Employee_Task_Api.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Employee_Task_Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddScoped<IQualificationRepository, QualificationRepository>();
            builder.Services.AddHttpClient<ILocationRepository, LocationRepository>();

            // ========================================
            // ?? Register Services (BLL Layer)
            // ========================================
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IQualificationService, QualificationService>();
            builder.Services.AddScoped<ILocationService, LocationService>();


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            //var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
            var MyAllowSpecificOrigins = "MyAllowSpecificOrigins";

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  policy =>
                                  {
                                      policy
                                        .AllowAnyOrigin()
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

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseStaticFiles();

            app.UseCors("MyAllowSpecificOrigins");

            app.MapControllers();

            app.Run();
        }
    }
}
