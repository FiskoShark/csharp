using System;
using System.Collections.Generic;
using System.Text;

using EFCoreFirstTask.Models;
using EFCoreFirstTask.Data;
namespace EFCoreFirstTask.Services

{
    internal class StudentService
    {
        public void AddStudent(AppDbContext context)
        {
            Console.Write("Введіть імя: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Введіть прізвище: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Введіть вік: ");
            int age = int.Parse(Console.ReadLine() ?? "0");

            Student student = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                Age = age
            };

            context.Students.Add(student);
            context.SaveChanges();
            Logger.Log($"Додано студента: {student.FirstName} {student.LastName}");
            Console.WriteLine("Студента успішно додано!");
        }

        public void ShowStudents(AppDbContext context)
        {
            var students = context.Students.ToList();
            foreach (var student in students)
            {
                Console.WriteLine(
                    $"{student.Id}. {student.FirstName} {student.LastName}, Age: {student.Age}");
            }
        }

        public void DeleteStudent(AppDbContext context)
        {
            ShowStudents(context);
            Console.Write("Введіть ID студента для видалення: ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            var student = context.Students.Find(id);
            if (student == null)
            {
                Console.WriteLine("Студент не знайдений.");
                return;
            }

            context.Students.Remove(student);
            context.SaveChanges();
            Logger.Log($"Видалено студента ID: {id}");
            Console.WriteLine("Студента успішно видалено!");
        }
    }
}
