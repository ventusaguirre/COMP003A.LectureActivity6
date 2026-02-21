namespace COMP003A.LectureActivity6
{
    internal class Program
    {
 
        static void Main(string[] args)
        {
            Student student1 = new Student("Link", 24);
            Student student2 = new Student("Zelda", 25); 

            student1.DisplayInfo();
            student2.DisplayInfo();
 
        }
    }
}
