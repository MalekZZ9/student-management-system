using Core.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Person> People { get; set; } = null!;
    public DbSet<Manager> Managers { get; set; } = null!;
    public DbSet<School> Schools { get; set; } = null!;
    public DbSet<Parent> Parents { get; set; } = null!;
    public DbSet<Student> Students { get; set; } = null!;
    public DbSet<Teacher> Teachers { get; set; } = null!;
    public DbSet<Class> Classes { get; set; } = null!;
    public DbSet<StudentParent> StudentParents { get; set; } = null!;
    public DbSet<ExamResult> ExamResults { get; set; } = null!;
    public DbSet<ClassSubject> ClassSubjects { get; set; } = null!;
    public DbSet<Subject> Subjects { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;
    public DbSet<Exam> Exams { get; set; } = null!;
    public DbSet<UserAccount> UserAccounts { get; set; } = null!;

    // because of the many-to-many relationship between Student and Parent, we need to configure the join table
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ClassSubject>()
            .HasOne(classSubject => classSubject.Teacher)
            .WithMany(teacher => teacher.ClassSubjects)
            .HasForeignKey(classSubject => classSubject.TeacherId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<StudentParent>()
            .HasOne(studentParent => studentParent.Parent)
            .WithMany(parent => parent.StudentParents)
            .HasForeignKey(studentParent => studentParent.ParentId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ExamResult>()
            .HasOne(result => result.Student)
            .WithMany(student => student.ExamResults)
            .HasForeignKey(result => result.StudentId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}