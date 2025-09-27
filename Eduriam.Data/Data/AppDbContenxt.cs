using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Exercises;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Services;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Data;

public class AppDbContenxt(DbContextOptions<AppDbContenxt> options) : IdentityDbContext<User, Role, int>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContenxt).Assembly);
        
        DataSeeder.SeedData(builder);
    }

    public DbSet<Following> Following { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Topic> Topics { get; set; }
    public DbSet<UserCourse> UserCourses { get; set; }
    public DbSet<UserTopic> UserTopics { get; set; }
    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<TopicLesson> TopicLessons { get; set; }
    public DbSet<UserLesson> UserLessons { get; set; }
    public DbSet<LessonItem> LessonItems { get; set; }
    public DbSet<Word> Words { get; set; }
    public DbSet<LessonItemLesson> LessonItemsLessons { get; set; }
    public DbSet<UserLessonItem> UserLessonItems { get; set; }
    public DbSet<LearningStep> LearningSteps { get; set; }
    public DbSet<LearningStepExercise> LearningStepExercises { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
    public DbSet<TextExercise> TextExercises { get; set; }
    public DbSet<BuildWordExercise> BuildWordExercises { get; set; }
    public DbSet<FillInSentenceExercise> FillInSentenceExercises { get; set; }
    public DbSet<FillInTableExercise> FillInTableExercises { get; set; }
    public DbSet<ListeningExercise> ListeningExercises { get; set; }
    public DbSet<ReadAloudExercise> ReadAloudExercises { get; set; }
    public DbSet<ReadingExercise> ReadingExercises { get; set; }
    public DbSet<RepeatAudioExercise> RepeatAudioExercises { get; set; }
    public DbSet<ShortListeningExercise> ShortListeningExercise { get; set; }
    public DbSet<SpeechExercise> SpeechExercise { get; set; }
}
