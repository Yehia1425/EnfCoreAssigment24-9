using AssigmentENF.Models;
using EnfAssigment02.Context;
using EnfCoreAssigment.Models;
using Microsoft.EntityFrameworkCore;

namespace EnfCoreAssigment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Example01

            //using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();

            //var airline = new AirLine
            //{
            //    AirLineName = "EgyptAir",
            //    Cont_Person = "Ahmed Ali",
            //    ContactAddress = "Cairo",


            //};
            //dbContext.Add(airline);
            //dbContext.SaveChanges();
            #endregion

            #region Example02
            //using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();

            //var egyptAir = dbContext.AirLines.FirstOrDefault(a => a.AirLineName == "EgyptAir");

            //var aircraft = new AirCraft
            //{
            //    Model = "Model01",
            //    Capacity = 180,
            //    AirLineManger = egyptAir
            //};

            //dbContext.AirCrafts.Add(aircraft);
            //dbContext.SaveChanges();
            #endregion

            #region Example03
            //using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();
            //var egyptAir = dbContext.AirLines
            // .FirstOrDefault(a => a.AirLineName == "EgyptAir");

            //var transaction = new Transaction01
            //{
            //    Amount = 50000,
            //    Description = "Tickets",
            //    AirlineRecord = egyptAir
            //};

            //dbContext.Transaction01s.Add(transaction);
            //dbContext.SaveChanges();
            #endregion

            #region Example04
            //using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();
            //var employees = dbContext.Employees
            //.Where(e => e.AirLineWork.AirLineName == "EgyptAir")
            //.ToList();

            //foreach (var emp in employees)
            //{
            //    Console.WriteLine($"Name: {emp.Name}, Position: {emp.Position}, Address: {emp.Address}");
            //}
            #endregion

            #region Example05
            //using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();

            //var transactions = dbContext.Transaction01s
            //    .Where(t => t.AirlineRecord.AirLineName == "EgyptAir")
            //    .Select(t => new
            //    {
            //        t.Id,
            //        t.Description,
            //        t.Amount
            //    })
            //    .ToList();

            //foreach (var t in transactions)
            //{
            //    Console.WriteLine($"Id: {t.Id}, Description: {t.Description}, Amount: {t.Amount}");
            //}

            #endregion

            #region Example06
            //using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();

            //var result = dbContext.Employees
            //    .GroupBy(e => e.AirLineWork.AirLineName)
            //    .Select(g => new
            //    {
            //        EmployeeCount = g.Count()
            //    })
            //    .ToList();

            //foreach (var item in result)
            //{
            //    Console.WriteLine($" Employees: {item.EmployeeCount}");
            //}
            #endregion

            #region Example07
            //using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();

            //var aircraft = dbContext.AirCrafts
            //    .FirstOrDefault(a => a.Model == "Model01");  

            //aircraft.Capacity = 200;

            //dbContext.SaveChanges();

            //Console.WriteLine($"Updated Aircraft {aircraft.Model} Capacity to {aircraft.Capacity}");
            #endregion

            #region Example08
            //using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();

            //var oldTransactions = dbContext.Transaction01s
            //    .Where(t => t.Date.Year < 2020)
            //    .ToList();

            //dbContext.Transaction01s.RemoveRange(oldTransactions);
            //dbContext.SaveChanges();

            //Console.WriteLine($"{oldTransactions.Count} transactions deleted (older than 2020).");
            #endregion

            #region Example09
            //using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();

            //var route = new Route
            //{
            //    Origin = "Cairo",
            //    Destination = "Dubai",
            //    Classification = "International",
            //    Distance = "2400 km"
            //};

            //dbContext.Routes.Add(route);
            //dbContext.SaveChanges();

            //Console.WriteLine("New route Cairo => Dubai inserted successfully.");
            #endregion

            #region Example10
            using AirlineCompanyDBContext dbContext = new AirlineCompanyDBContext();

           
            var aircraft = dbContext.AirCrafts
                .FirstOrDefault(a => a.Model == "Model01");

          
            var route = dbContext.Routes
                .FirstOrDefault(r => r.Origin == "Cairo" && r.Destination == "Dubai");

          
            var aircraftRoute = new AircraftRoute
            {
                AircraftId = aircraft.Id,
                RouteId = route.Id,
                Duration = 4,
                price = 3000,
                Arrival = "Dubai",
                Departure = "Cairo",
                Num_Of_Passengers = aircraft.Capacity
            };

            dbContext.AirCarft_Routes.Add(aircraftRoute);
            dbContext.SaveChanges();

            Console.WriteLine("Aircraft Model01 assigned to Cairo => Dubai successfully.");
            #endregion
        }
    }
}
