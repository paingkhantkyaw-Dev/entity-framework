using entity_framework;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SLHDotNetTrainingInPersonBatch1_1.ConsoleApp
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            SqlConnectionStringBuilder sb = new SqlConnectionStringBuilder()
            {
                DataSource = ".",
                InitialCatalog = "paing-khant",
                UserID = "sa",
                Password = "sasa@123",
                TrustServerCertificate = true
            };
            optionsBuilder.UseSqlServer(sb.ConnectionString);
        }

        public DbSet<studentDTO> Students { get; set; }

        

        public void Read()
        {
            AppDbContext db = new AppDbContext();
            List<studentDTO> lst = db.Students.ToList();
            foreach (var item in lst)
            {
                Console.WriteLine($"{item.StudentId} - {item.StudentName}");
            }
            studentDTO student = new studentDTO()
            {
                

                StudentName = "Khin",

                StudentFatherName = "UAung",

                DateOfBirth = new DateTime(2005,12,12),

                Gender = "Male"

            };
            db.Students.Add(student);
            int result = db.SaveChanges();
            Console.WriteLine("Success.");


            studentDTO? editStudent = db.Students.Where(x => x.StudentId == 10).FirstOrDefault();
            if (editStudent is not null)
            {
                editStudent.StudentFatherName = "New Father Name";
                db.SaveChanges();

            }
            studentDTO? removeStudent = db.Students.Where(x => x.StudentId == 11).FirstOrDefault();
            if (removeStudent is not null)
            {
                db.Students.Remove(removeStudent);
                db.SaveChanges();


            }
            Console.ReadLine();

        }

        
    }
}
