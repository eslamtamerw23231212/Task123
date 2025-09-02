//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace Task123
//{
//    internal class CourseConfiguration : IEntityTypeConfiguration<Course>
//    {
//        public void Configure(EntityTypeBuilder<Course> builder)
//        {
//            builder.HasOne(c => c.Department)
//                   .WithMany(d => d.Courses)
//                   .HasForeignKey(c => c.DeptId)
//                   .OnDelete(DeleteBehavior.NoAction);
//        }
//    }
//}
