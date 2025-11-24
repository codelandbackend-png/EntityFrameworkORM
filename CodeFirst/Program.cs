// See https://aka.ms/new-console-template for more information
using CodeFirst.DAL.Context;
using CodeFirst.Entities;

Console.WriteLine("Hello, World!");


ApplicationDB applicationDB = new ApplicationDB();




//var addcar = new Car
//{
//    Name = "Kia",
//    Description = "Black",
//    Deleted = 0
//};

//applicationDB.Cars.Add(addcar);
//applicationDB.SaveChanges();

var carFind = applicationDB.Cars.FirstOrDefault(x => x.Id == 2);

//carFind.Name = "Hyundai";
//carFind.Description= "Elentra";

//applicationDB.Cars.Update(carFind);
//applicationDB.SaveChanges();

//HARD DELETE

//applicationDB.Cars.Remove(carFind);
//applicationDB.SaveChanges();


//Soft Delete
// carFind.Deleted = carFind.Id;
//applicationDB.Cars.Update(carFind);
//applicationDB.SaveChanges();


var carlist = applicationDB.Cars.Where(x=>x.Deleted==0).ToList();
foreach (var car in carlist)
{
    Console.WriteLine(car.Name);
}


