using Microsoft.Extensions.DependencyInjection;
using SIMS.Domain.Abstractions;
using SIMS.Infrastructure.Csv;
using SIMS.Infrastructure.Factories;
using SIMS.Infrastructure.Options;
using SIMS.Infrastructure.Seeding;
using SIMS.Infrastructure.Security;

namespace SIMS.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddSimsInfrastructure(
            this IServiceCollection services,
            string dataDirectory)
        {
            ArgumentNullException.ThrowIfNull(services);

            if (string.IsNullOrWhiteSpace(dataDirectory))
            {
                throw new ArgumentException("Data directory is required.", nameof(dataDirectory));
            }

            var absoluteDirectory = Path.GetFullPath(dataDirectory);
            Directory.CreateDirectory(absoluteDirectory);

            services.AddSingleton(new CsvOptions { DataDirectory = absoluteDirectory });

            services.AddSingleton<IStudentRepository, CsvStudentRepository>();
            services.AddSingleton<ICourseRepository, CsvCourseRepository>();
            services.AddSingleton<IEnrollmentRepository, CsvEnrollmentRepository>();
            services.AddSingleton<IUserRepository, CsvUserRepository>();
            services.AddSingleton<ITeacherRepository, CsvTeacherRepository>();
            services.AddSingleton<ITimetableRepository, CsvTimetableRepository>();

            services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
            services.AddSingleton<IUserFactory, AppUserFactory>();

            services.AddScoped<CsvDataSeeder>();
            services.AddScoped<IDataSeeder>(sp => sp.GetRequiredService<CsvDataSeeder>());

            return services;
        }
    }
}
