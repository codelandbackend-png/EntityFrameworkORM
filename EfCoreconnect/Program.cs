// See https://aka.ms/new-console-template for more information

using EfCoreconnect;

Console.WriteLine("Hello, World!");

HumanContext humanContext = new();


var stduentnew = new Student
{
    Name = "Ceyhun",
    Surname = "Islamov"

};

humanContext.Students.Add(stduentnew);

humanContext.SaveChanges();


var studentList=humanContext.Students.ToList();

foreach (var item in studentList)
{
    Console.WriteLine(item.Name);
}

//findstudent.Deleted = findstudent.Id;

//humanContext.Students.Update(findstudent);
//humanContext.SaveChanges();



//findstudent.Name = "AaA";
//findstudent.Surname = "bABSB";


//humanContext.Students.Update(findstudent);


