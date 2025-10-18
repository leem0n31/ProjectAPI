using BusinessLogic.Interfaces;
using BusinessLogic.Services;
using DataAccess.Models;
using DataAccess.Wrapper;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<Proect1Context>(options => options.UseSqlServer("Server=DESKTOP-K6LFJKO;Database=proect1;User Id=sa;Password=12345;TrustServerCertificate=true;"));

            builder.Services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IAbsenceService, AbsenceService>(); // Добавьте эту строку
            builder.Services.AddScoped<IDutyScheduleService, DutyScheduleService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<IStudyGroupService, StudyGroupService>();
            builder.Services.AddScoped<IGroupMembershipService, GroupMembershipService>();
            builder.Services.AddScoped<IDutyDebtService, DutyDebtService>();
            builder.Services.AddScoped<IReplacementRequestService, ReplacementRequestService>();
            builder.Services.AddScoped<IRoleAssignmentService, RoleAssignmentService>();

            var app = builder.Build();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}