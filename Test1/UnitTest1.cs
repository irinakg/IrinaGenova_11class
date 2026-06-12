using IrinaGenova_11class.Data;
using IrinaGenova_11class.Data.Models;
using Microsoft.EntityFrameworkCore;
using IrinaGenova_11class.Controllers;
using NUnit.Framework.Legacy;

namespace Test1

{
    public class Tests
    {
        private BooksAppContext context;
        private UserController controller;
        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<BooksAppContext>().UseInMemoryDatabase(databaseName: "BooksDb").Options;
            context = new BooksAppContext(options);
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            var user = new Users
            {
                    Id = 1,
                    Name = "Iva",
                    Surname="Georgieva",
                    Age = 19,
                    Username = "Ivvvv",
                    Password = "12345678",
                    Email = "iva@abv.bg"
            };
            context.Users.Add(user);
            context.SaveChanges();
            controller = new UserController(context);
        }
        [TearDown]
        public void TearDown()
        { 
            context.Dispose(); 
        }
        [Test]
        public void GetAll_ReturnUsers()
        {
            var result = controller.GetAll();
            ClassicAssert.AreEqual(1, result.Count);
            ClassicAssert.AreEqual("Iva", result[0].Name);
        }
        [Test]
        public void Get_ValidId_ReturnsNull()
        {
                var res = controller.GetById(1);
            ClassicAssert.NotNull(res);
            ClassicAssert.AreEqual(19, res.Age);
        }
        [Test]
        public void Get_InvalidId_ReturnsNull()
        {
            var res = controller.GetById(199);
            ClassicAssert.IsNull(res);
        }
        [Test]
        public void AddUser_AddsSuccessfully()
        {
            Users userAdded = new Users { Id = 2, Name = "Anna",Surname="Ivanova" ,Age = 34, Username = "Annnn", Email = "anna@gmail.com", Password = "12345678" };
            controller.Add(userAdded);
            var added = context.Users.FirstOrDefault(u => u.Name == "Anna");
            ClassicAssert.AreEqual(34, added.Age);
        }
        [Test]
        public void UpdateUser_ExistingUser_UpdatesSuccessfully()
        {
            var originalUser = new Users
            {
                Id = 3,
                Name = "Anna",
                Surname="Ivanova",
                Age = 34,
                Username = "Annnn",
                Email = "anna@gmail.com",
                Password = "12345678"
            };
            context.Users.Add(originalUser);
            context.SaveChanges();
            var updatedUser = new Users
            {
                Id = 3,
                Name = "Anna-Maria",
                Surname="Petrova",
                Username = "Annnn",
                Age = 56,
                Email = "anna-maria@gmail.com",
                Password = "12345678"
            };
            controller.Update(updatedUser);
            var updated = context.Users.FirstOrDefault(u => u.Id == 3);
            ClassicAssert.NotNull(updated);
            ClassicAssert.AreEqual("Anna-Maria", updated.Name);
            ClassicAssert.AreEqual(56, updated.Age);
            ClassicAssert.AreEqual("anna-maria@gmail.com", updated.Email);
        }
        [Test]
        public void Delete_ExistingReservation_RemovesSuccessfully()
        {
            controller.Delete(1);
            var deleted = context.Users.Find(1);
            ClassicAssert.IsNull(deleted);
        }
    }
}



