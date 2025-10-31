using Moq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UrlShortener.Api.Controllers;
using UrlShortener.Api.Data;
using UrlShortener.Api.Data.Models;
using UrlShortener.Api.Services;

namespace UrlShortener.Api.Tests
{
    public class UrlControllerTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            var dbContext = new ApplicationDbContext(options);
            dbContext.Database.EnsureCreated();
            return dbContext;
        }

        private UrlController CreateControllerWithUser(
            ApplicationDbContext dbContext,
            string userId,
            string userRole = "User")
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, userRole)   
            }, "test"));

            var mockShorteningService = new Mock<IShorteningService>();

            var controller = new UrlController(dbContext, null, mockShorteningService.Object);

            controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext() { User = user }
            };

            return controller;
        }

        [Fact]
        public async Task DeleteUrl_AsAdmin_DeletesAnyUrl()
        {
            var db = GetInMemoryDbContext();

            var url = new ShortenedUrl { Id = 1, LongUrl = "test.com", ShortCode = "123", CreatedById = "user-123" };
            db.Urls.Add(url);
            await db.SaveChangesAsync();

            var controller = CreateControllerWithUser(db, "admin-id", "Admin");

            var result = await controller.DeleteUrl(1);

            Assert.IsType<NoContentResult>(result);
            Assert.Empty(db.Urls);
        }

        [Fact]
        public async Task DeleteUrl_AsUser_CannotDeleteAnotherUsersUrl()
        {
            var db = GetInMemoryDbContext();

            var url = new ShortenedUrl { Id = 1, LongUrl = "test.com", ShortCode = "123", CreatedById = "user-owner" };
            db.Urls.Add(url);
            await db.SaveChangesAsync();

            var controller = CreateControllerWithUser(db, "user-attacker", "User");

            var result = await controller.DeleteUrl(1);

            Assert.IsType<ForbidResult>(result);
            Assert.Single(db.Urls);
        }

        [Fact]
        public async Task DeleteUrl_AsUser_CanDeleteOwnUrl()
        {
            var db = GetInMemoryDbContext();

            var url = new ShortenedUrl { Id = 1, LongUrl = "test.com", ShortCode = "123", CreatedById = "user-owner" };
            db.Urls.Add(url);
            await db.SaveChangesAsync();

            var controller = CreateControllerWithUser(db, "user-owner", "User");

            var result = await controller.DeleteUrl(1);

            Assert.IsType<NoContentResult>(result);
            Assert.Empty(db.Urls);
        }
    }
}