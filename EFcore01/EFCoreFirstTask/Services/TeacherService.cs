using System;
using System.Collections.Generic;
using System.Text;

using EFCoreFirstTask.Services;
using EFCoreFirstTask.Models;
using EFCoreFirstTask.Data;

namespace EFCoreFirstTask.Services
{
    internal class TeacherService
    {
        public void AddTeacher(AppDbContext context)
        {
            Console.Write("Введіть ім'я викладача: ");
            string firstName = Console.ReadLine() ?? "";

            Console.Write("Введіть прізвище викладача: ");
            string lastName = Console.ReadLine() ?? "";

            Console.Write("Введіть предмет викладача: ");
            string subject = Console.ReadLine() ?? "";

            Teacher teacher = new Teacher
            {
                FirstName = firstName,
                LastName = lastName,
                Subject = subject
            };

            context.Teachers.Add(teacher);
            context.SaveChanges();
            Logger.Log($"Додано викладача: {teacher.FirstName} {teacher.LastName}");
            Console.WriteLine("Викладача успішно додано!");
        }

        public void ShowTeachers(AppDbContext context)
        {
            var teachers = context.Teachers.ToList();
            foreach (var teacher in teachers)
            {
                Console.WriteLine(
                    $"{teacher.Id}. {teacher.FirstName} {teacher.LastName}, предмет: {teacher.Subject}");
            }
        }

        public void DeleteTeacher(AppDbContext context)
        {
            ShowTeachers(context);
            Console.Write("Введіть ID викладача для видалення: ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            var teacher = context.Teachers.Find(id);
            if (teacher == null)
            {
                Console.WriteLine("Викладача не знайдено.");
                return;
            }

            context.Teachers.Remove(teacher);
            context.SaveChanges();
            Logger.Log($"Видалено викладача ID: {id}");
            Console.WriteLine("Викладача успішно видалено!");
        }
    }
}
