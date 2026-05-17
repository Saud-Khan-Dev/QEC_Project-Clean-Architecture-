using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities;
using Qec.Domain.Entities.cs;
using Qec.Infrastructure.Persistence.EntityConfiguration;


namespace Qec.Infrastructure.Persistence.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
  public DbSet<User> Users { get; set; } = null!;
  public DbSet<Admin> Admins { get; set; } = null!;
  public DbSet<Faculty> Faculties { get; set; } = null!;
  public DbSet<Student> Students { get; set; } = null!;
  public DbSet<Organization> Organizations { get; set; } = null!;
  public DbSet<Class> Classes { get; set; } = null!;
  public DbSet<Course> Courses { get; set; } = null!;
  public DbSet<TeachingAssignment> TeachingAssignments { get; set; } = null!;
  public DbSet<StudentEnrollment> StudentEnrollments { get; set; } = null!;
  public DbSet<StudentRequest> StudentRequestsForClassEnrollment { get; set; } = null!;
  public DbSet<Assessment> Assessments { get; set; } = null!;
  public DbSet<StudentAssessment> StudentAssessments { get; set; } = null!;
  public DbSet<Feedback> Feedbacks { get; set; } = null!;
  public DbSet<FeedbackQuestions> FeedbackQuestions { get; set; } = null!;
  public DbSet<FeedbackQuestionAnswers> SubmittedFeedbackAnswers { get; set; } = null!;
  public DbSet<FeedbackSubmission> FeedbackSubmissions { get; set; } = null!;
  public DbSet<McqAssessmentOnline> McqAssessmentOnlines { get; set; } = null!;
  public DbSet<McqQuestion> McqQuestions { get; set; } = null!;
  public DbSet<McqSubmission> McqSubmissions { get; set; } = null!;
  public DbSet<McqSubmissionAnswer> McqSubmissionAnswers { get; set; } = null!;
  public DbSet<DocumentTemplate> DocumentTemplates { get; set; } = null!;
  public DbSet<DocumentTemplateKeyword> DocumentTemplateKeywords { get; set; } = null!;
  public DbSet<Address> Addresses { get; set; } = null!;
  public DbSet<DocumentSubmitted> DocumentSubmitteds { get; set; } = null!;
  public DbSet<StudyMaterial> StudyMaterials { get; set; } = null!;
  public DbSet<AssignmentTemplate> AssignmentTemplates { get; set; } = null!;
  public DbSet<AssignmentSubmission> AssignmentSubmissions { get; set; } = null!;





  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
    modelBuilder.ApplyConfiguration(new AdminEntityConfiguration());
    modelBuilder.ApplyConfiguration(new FacultyEntityConfiguration());
    modelBuilder.ApplyConfiguration(new StudentEntityConfiguration());
    modelBuilder.ApplyConfiguration(new OrganizationConfiguration());
    modelBuilder.ApplyConfiguration(new ClassConfiguration());
    modelBuilder.ApplyConfiguration(new CourseConfiguration());
    modelBuilder.ApplyConfiguration(new TeachingAssignmentConfiguration());
    modelBuilder.ApplyConfiguration(new StudentEnrollmentConfiguration());
    modelBuilder.ApplyConfiguration(new StudentRequestConfiguration());
    modelBuilder.ApplyConfiguration(new AssessmentConfiguration());
    modelBuilder.ApplyConfiguration(new StudentAssessmentConfiguration());
    modelBuilder.ApplyConfiguration(new FeedbackConfiguration());
    modelBuilder.ApplyConfiguration(new FeedbackSubmissionConfiguration());
    modelBuilder.ApplyConfiguration(new McqAssessmentOnlineConfiguration());
    modelBuilder.ApplyConfiguration(new McqQuestionConfiguration());
    modelBuilder.ApplyConfiguration(new McqSubmissionConfiguration());
    modelBuilder.ApplyConfiguration(new McqSubmissionAnswerConfiguration());
    modelBuilder.ApplyConfiguration(new DocumentTemplateConfiguration());
    modelBuilder.ApplyConfiguration(new DocumentTemplateKeywordConfiguration());
    modelBuilder.ApplyConfiguration(new AddressConfiguration());
    modelBuilder.ApplyConfiguration(new DocumentSubmittedConfiguration());
    modelBuilder.ApplyConfiguration(new StudyMaterialConfiguration());
    modelBuilder.ApplyConfiguration(new FeedbackQuestionsConfiguration());
    modelBuilder.ApplyConfiguration(new FeedbackAnswersConfiguration());
    modelBuilder.ApplyConfiguration(new AssignmentTemplateConfiguration());
    modelBuilder.ApplyConfiguration(new AssignmentSubmissionConfiguration());



  }
}

