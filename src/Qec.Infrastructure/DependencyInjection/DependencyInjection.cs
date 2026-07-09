using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Interface.Service.AiService;
using Qec.Application.Common.Interface.Service.FileExtractionService;
using Qec.Application.Common.Interface.Service.FileStorageService;
using Qec.Application.Common.Interface.Service.OcrService;
using Qec.Application.Common.Interface.Token;
using Qec.Domain.Repository.IAddressRepository;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.ICourseRepository;
using Qec.Domain.Repository.IDocumentSubmittedRepository;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IFeedbackRepository;
using Qec.Domain.Repository.IFeedbackSubmissionRepository;
using Qec.Domain.Repository.IMcqAssessmentOnlineRepository;
using Qec.Domain.Repository.IMcqSubmissionRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentAssessmentRepository;
using Qec.Domain.Repository.IStudentEnrollmentInClass;
using Qec.Domain.Repository.IStudentRequestRepository;
using Qec.Domain.Repository.IStudyMaterialRepository;
using Qec.Domain.Repository.ITeachingAssignmentsRepository;
using Qec.Domain.Repository.IUserRepository;
using Qec.Infrastructure.Configuration;
using Qec.Infrastructure.Persistence.Data;
using Qec.Infrastructure.Persistence.Repository.AddressRepository;
using Qec.Infrastructure.Persistence.Repository.AssessmentRepository;
using Qec.Infrastructure.Persistence.Repository.ClassRepository;
using Qec.Infrastructure.Persistence.Repository.CourseRepository;
using Qec.Infrastructure.Persistence.Repository.DocumentSubmittedRepository;
using Qec.Infrastructure.Persistence.Repository.DocumentTemplateRepository;
using Qec.Infrastructure.Persistence.Repository.FeedbackRepository;
using Qec.Infrastructure.Persistence.Repository.FeedbackSubmissionRepository;
using Qec.Infrastructure.Persistence.Repository.McqAssessmentOnlineRepository;
using Qec.Infrastructure.Persistence.Repository.McqSubmissionRepository;
using Qec.Infrastructure.Persistence.Repository.OrganizationRepository;
using Qec.Infrastructure.Persistence.Repository.StudentAssessmentRepository;
using Qec.Infrastructure.Persistence.Repository.StudentEnrollmentInClassRepository;
using Qec.Infrastructure.Persistence.Repository.StudentRequestRepository;
using Qec.Infrastructure.Persistence.Repository.StudyMaterialRepository;
using Qec.Infrastructure.Persistence.Repository.TeachingAssignmentsRepository;
using Qec.Infrastructure.Persistence.Repository.UserRepository;
using Qec.Infrastructure.Security.PasswordHasher;
using Qec.Infrastructure.Security.Token;
using Qec.Infrastructure.Services.Ai;
using Qec.Infrastructure.Services.FileExtraction;
using Qec.Infrastructure.Services.FileStorage;
using Qec.Infrastructure.Services.Ocr;

namespace Qec.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
   public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
   {
      services.AddDbContext<ApplicationDbContext>(options =>
         {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
            sqlServerOptionsAction: sqlOptions =>
            {
               sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5, // Try 5 times
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
            }

            );

         });

      services.AddStackExchangeRedisCache(
       option =>
       {
          option.Configuration = configuration.GetConnectionString("Redis");
          option.InstanceName = "Qec_project";
       }

      );
      services.AddHttpClient();
      services.AddScoped<IUserRepository, UserRepository>();
      services.AddScoped<IOrganizationRepository, OrganizationRepository>();
      services.AddScoped<IClassRepository, ClassRepository>();
      services.AddScoped<ICourseRepository, CourseRepository>();
      services.AddScoped<IStudentRequestRepository, StudentRequestRepository>();
      services.AddScoped<IStudentEnrollmentInClass, StudentEnrollmentInClassRepository>();
      services.AddScoped<ITeachingAssignmentsRepository, TeachingAssignmentsRepository>();
      services.AddScoped<IAssessmentRepository, AssessmentRepository>();
      services.AddScoped<IStudentAssessmentRepository, StudentAssessmentRepository>();
      services.AddScoped<IFeedbackRepository, FeedbackRepository>();
      services.AddScoped<IFeedbackSubmissionRepository, FeedbackSubmissionRepository>();
      services.AddScoped<IMcqAssessmentOnlineRepository, McqAssessmentOnlineRepository>();
      services.AddScoped<IMcqSubmissionRepository, McqSubmissionRepository>();
      services.AddScoped<IDocumentTemplateRepository, DocumentTemplateRepository>();
      services.AddScoped<IAddressRepository, AddressRepository>();
      services.AddScoped<IDocumentSubmittedRepository, DocumentSubmittedRepository>();
      services.AddScoped<IFileStorageService, FileStorageService>();
      services.AddScoped<IOcrExtractionService, OcrService>();
      services.AddScoped<IFileExtractionService, FileExtraction>();
      services.AddScoped<IPdfTextExtractor, PdfExtraction>();
      services.AddScoped<IWordFileExtraction, WordFileTextExtraction>();

      services.AddScoped<IAiService, Ai>();
      services.AddScoped<IKeywordExtractionAI, KeywordExtractionAI>();
      services.AddScoped<IStudyMaterialRepository, StudyMaterialRepository>();
      services.AddScoped<IAssignmentTemplateRepository, AssignmentTemplateRepository>();
      services.AddScoped<IAssignmentSubmissionRepository, AssignmentSubmissionRepository>();
      //Services 
      services.AddSingleton<ICacheService, RedisCacheService>();
      services.AddSingleton<INotificationService, SendOTPNotificationByEmail>();






      //Configuration
      services.Configure<JwtSetting>(configuration.GetSection(JwtSetting.SectionName));
      services.Configure<AiSettings>(configuration.GetSection(AiSettings.SectionName));



      //JWT Section
      services.AddSingleton<IJwtToken, JwtToken>();
      services.AddSingleton<IHasher, PasswordHasher>();
      return services;
   }

}