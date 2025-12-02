using DemoApp2025Autumn.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System;

namespace DemoApp2025Autumn.App.Tests
{
    public class PersonServiceUnitTests
    {
        // Given_When_Then naming convention
        // Microsoft.EntityFrameworkCore.InMemory
        // NSubstitute for mocking
        // xUnit for testing

        private DemoAppContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<DemoAppContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            return new DemoAppContext(options);
        }

        private PersonService CreateService(DemoAppContext context)
        {
            var logger = Substitute.For<ILogger<PersonService>>();

            return new PersonService(logger, context);
        }

        [Fact]
        public async Task GivenValidPerson_WhenIsValid_PersonIsSaved()
        {
            // Arrange
            var context = CreateContext("AddPersonDb");
            var service = CreateService(context);

            var person = new Person
            {
                Id = "1",
                Name = "Alice",
                EmailAddress = "alice@test.com",
                Birthday = new DateOnly(1995, 5, 12),
                Items = new List<Item>()
            };

            // Act
            await service.AddPerson(person);
            var saved = await context.People.FindAsync("1");

            // Assert
            Assert.NotNull(saved);
            Assert.Equal("Alice", saved.Name);
        }

        [Fact]
        public async Task GivenExistingPersonId_GetPersonById_ReturnsPerson()
        {
            // Arrange
            var context = CreateContext("GetPersonDb");

            var person = new Person
            {
                Id = "2",
                Name = "Bob",
                EmailAddress = "bob@test.com",
                Birthday = new DateOnly(1993, 2, 20)
            };

            context.People.Add(person);
            await context.SaveChangesAsync();

            var service = CreateService(context);

            // Act
            var result = await service.GetPersonById("2");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Bob", result.Name);
        }

        [Fact]
        public async Task GetPersonById_GivenNonExistingId_WhenQueried_ThenReturnsNull()
        {
            // Arrange
            var context = CreateContext("GetPersonNullDb");
            var service = CreateService(context);

            // Act
            var result = await service.GetPersonById("404");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GivenExistingPerson_DeletePerson_PersonIsRemoved()
        {
            // Arrange
            var context = CreateContext("DeleteDb");

            var person = new Person
            {
                Id = "3",
                Name = "Charlie",
                EmailAddress = "charlie@test.com",
                Birthday = new DateOnly(1991, 11, 1),
                Items = new List<Item>
                {
                    new Item { Id = "i1", Name = "Hat" }
                }
            };

            context.People.Add(person);
            await context.SaveChangesAsync();

            var service = CreateService(context);

            // Act
            await service.DeletePerson("3");
            var result = await context.People.FindAsync("3");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GivenPerson_UpdatePerson_FieldsAreModified()
        {
            // Arrange
            var context = CreateContext("UpdateDb");

            var person = new Person
            {
                Id = "4",
                Name = "David",
                EmailAddress = "old@test.com",
                Birthday = new DateOnly(1992, 1, 1)
            };

            context.People.Add(person);
            await context.SaveChangesAsync();

            var service = CreateService(context);

            var updated = new Person
            {
                Id = "4",
                Name = "Dave",
                EmailAddress = "dave@test.com",
                Birthday = new DateOnly(1996, 7, 7),
                Items = new List<Item>()
            };

            // Act
            await service.UpdatePerson(updated);
            var result = await context.People.FindAsync("4");

            // Assert
            Assert.Equal("Dave", result.Name);
            Assert.Equal("dave@test.com", result.EmailAddress);
        }

        [Fact]
        public async Task DatabaseWithPeople_GetPeople_ReturnsAllPeople()
        {
            // Arrange
            var context = CreateContext("GetAllDb");

            context.People.Add(new Person { Id = "10", Name = "Anna", Birthday = new DateOnly(1993, 3, 3) });
            context.People.Add(new Person { Id = "11", Name = "Bela", Birthday = new DateOnly(1994, 4, 4) });
            await context.SaveChangesAsync();

            var service = CreateService(context);

            // Act
            var list = await service.GetPeople();

            // Assert
            Assert.Equal(2, list.Count);
        }
    }
}
