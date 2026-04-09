
using Microsoft.EntityFrameworkCore;
using SGS.Trainix.DataContext;
using SGS.Trainix.Services;
using SGS.Trainix.Services.Contract;

namespace SGS.Trainix
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<ITrainingPlanService, TrainingPlanService>();
            builder.Services.AddScoped<IDailySessionService, DailySessionService>();
            builder.Services.AddScoped<IQnaService, QnaService>();
            builder.Services.AddScoped<IQuizService, QuizService>();
            builder.Services.AddScoped<ISyllabusService, SyllabusService>();
            builder.Services.AddScoped<IAdminService, AdminService>();
            builder.Services.AddScoped<IOpenAiService, OpenAiService>();
            builder.Services.AddScoped<IVectorSearchService, PineconeVectorSearchService>();
            //builder.Services.AddScoped<VectorIngestionService>();
            //builder.Services.AddScoped<QuizGeneratorService>();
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
