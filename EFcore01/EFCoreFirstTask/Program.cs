
using EFCoreFirstTask.Data;
using EFCoreFirstTask.Services;

namespace EFCoreFirstTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            using AppDbContext context = new AppDbContext();
            context.Database.EnsureCreated();

            StudentService studentService = new StudentService();
            CourseService courseService = new CourseService();
            TeacherService teacherService = new TeacherService();

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ ===");
                Console.WriteLine("1. Студенти");
                Console.WriteLine("2. Курси");
                Console.WriteLine("3. Викладачі");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1":
                        RunSubMenu(context, "Студенти",
                            studentService.AddStudent,
                            studentService.ShowStudents,
                            studentService.DeleteStudent);
                        break;

                    case "2":
                        RunSubMenu(context, "Курси",
                            courseService.AddCourse,
                            courseService.ShowCourses,
                            courseService.DeleteCourse);
                        break;

                    case "3":
                        RunSubMenu(context, "Викладачі",
                            teacherService.AddTeacher,
                            teacherService.ShowTeachers,
                            teacherService.DeleteTeacher);
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
            Console.WriteLine("Програму завершено.");
        }

        static void RunSubMenu(
            AppDbContext context,
            string title,

            Action<AppDbContext> add,
            Action<AppDbContext> show,
            Action<AppDbContext> delete)
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.WriteLine($"\n=== {title.ToUpper()} ===");
                Console.WriteLine("1. Додати");
                Console.WriteLine("2. Показати всіх");
                Console.WriteLine("3. Видалити");
                Console.WriteLine("0. Назад");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1":
                        add(context);
                        break;

                    case "2":
                        show(context);
                        break;

                    case "3":
                        delete(context);
                        break;

                    case "0":
                        inMenu = false;
                        break;

                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }
    }
}

