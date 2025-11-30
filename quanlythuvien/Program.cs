
using DAO;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using quanlythuvien.BUS;
using quanlythuvien.DAO;
using quanlythuvien.Entities;
using quanlythuvien.GUI;

namespace quanlythuvien
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            var host = CreateHostBuilder().Build();
            ServiceProvider = host.Services;
            Application.Run(ServiceProvider.GetRequiredService<MainForm>());
        }

        static IHostBuilder CreateHostBuilder()
        {
            return Host.CreateDefaultBuilder().ConfigureServices(services =>
            {
                services.AddDbContext<AppDbContext>();

                services.AddScoped<BookDAO>();
                services.AddScoped<AuthorDAO>();
                services.AddScoped<CategoryDAO>();
                services.AddScoped<PublisherDAO>();
                services.AddScoped<MemberDAO>();
                services.AddScoped<LoanDAO>();
                services.AddScoped<LoanDetailDAO>();


                services.AddScoped<BookBUS>();
                services.AddScoped<AuthorBUS>();
                services.AddScoped<CategoryBUS>();
                services.AddScoped<PublisherBUS>();
                services.AddScoped<MemberBUS>();
                services.AddScoped<LoanBUS>();

                services.AddTransient<MainForm>();
                services.AddTransient<BooksForm>();
                services.AddTransient<BookModalForm>();
                services.AddTransient<AuthorForm>();
                services.AddTransient<BorrowBookForm>();
                services.AddTransient<BorrowReturnForm>();
                services.AddTransient<FineForm>();
                services.AddTransient<MembersForm>();
                services.AddTransient<PublisherForm>();
                services.AddTransient<StaffForm>();


            });
        }
    }
}
