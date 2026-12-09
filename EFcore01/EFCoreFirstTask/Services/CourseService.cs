using System;
using System.Collections.Generic;
using System.Text;

using EFCoreFirstTask.Services;
using EFCoreFirstTask.Models;
using EFCoreFirstTask.Data;

namespace EFCoreFirstTask.Services
{
    internal class CourseService
    {
        public void AddCourse(AppDbContext context)
        {
            Console.Write("Введіть назву курсу: ");
            string title = Console.ReadLine() ?? "";

            Console.Write("Введіть кількість годин: ");
            int hours = int.Parse(Console.ReadLine() ?? "0");

            Course course = new Course
            {
                Title = title,
                Hours = hours
            };

            context.Courses.Add(course);
            context.SaveChanges();
            Logger.Log($"Додано курс: {course.Title}");
            Console.WriteLine("Курс успішно додано!");
        }

        public void ShowCourses(AppDbContext context)
        {
            var courses = context.Courses.ToList();
            foreach (var course in courses)
            {
                Console.WriteLine(
                    $"{course.Id}. {course.Title}, годин: {course.Hours}");
            }
        }

        public void DeleteCourse(AppDbContext context)
        {
            ShowCourses(context);
            Console.Write("Введіть ID курсу для видалення: ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            var course = context.Courses.Find(id);
            if (course == null)
            {
                Console.WriteLine("Курс не знайдено.");
                return;
            }

            context.Courses.Remove(course);
            context.SaveChanges();
            Logger.Log($"Видалено курс ID: {id}");
            Console.WriteLine("Курс успішно видалено!");
        }
    }
}
