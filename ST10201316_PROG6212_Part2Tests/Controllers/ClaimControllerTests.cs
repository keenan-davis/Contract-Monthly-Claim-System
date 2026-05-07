using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ST10201316_PROG6212_Part2.Controllers;
using ST10201316_PROG6212_Part2.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ST10201316_PROG6212_Part2.Controllers.Tests
{
  

    [TestClass]
    public class ClaimControllerTests
    {
        private IWebHostEnvironment _environment;
        private ClaimController _controller;

        [TestInitialize]
        public void Setup()
        {
            // basic web host environment
            var webHostEnvironment = new TestWebHostEnvironment();
            _controller = new ClaimController(webHostEnvironment);
        }

        // test environment class
        private class TestWebHostEnvironment : IWebHostEnvironment
        {
            public string WebRootPath { get; set; } = "wwwroot";
            public string ApplicationName { get; set; } = "";
            public string ContentRootPath { get; set; } = "";
            public string EnvironmentName { get; set; } = "Development";
            public IFileProvider WebRootFileProvider { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
            public IFileProvider ContentRootFileProvider { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        }

        [TestMethod]
        public void TestSubmitClaim()
        {
            
            var claim = new Claims
            {
                Id = 1,
                HoursWorked = 8,
                HourlyRate = 100,
                AdditionalNotes = "Test claim"
            };

            
            var result = _controller.Submit(claim, null);

           
            Assert.IsNotNull(result);
        }

        [TestMethod]
        public void TestTrackExistingClaim()
        {
            var claim = new Claims
            {
                HoursWorked = 8,
                HourlyRate = 100,
                AdditionalNotes = "Test claim"
            };

            // Add a model error to make ModelState invalid
            _controller.ModelState.AddModelError("test", "test error");

            // Submit the claim
            var submitResult = _controller.Submit(claim, null);
            Assert.IsInstanceOfType(submitResult, typeof(RedirectToActionResult));

            var redirectResult = submitResult as RedirectToActionResult;
            Assert.IsNotNull(redirectResult);

            // Get the ID from the route values
            var id = (int)redirectResult.RouteValues["id"];

            // Track the claim
            var trackResult = _controller.TrackClaim(id);
            Assert.IsInstanceOfType(trackResult, typeof(ViewResult));

            var viewResult = trackResult as ViewResult;
            Assert.IsNotNull(viewResult);

            var trackedClaim = viewResult.Model as Claims;
            Assert.IsNotNull(trackedClaim);
            Assert.AreEqual(8, trackedClaim.HoursWorked);
            Assert.AreEqual(100, trackedClaim.HourlyRate);
        }


        [TestMethod]
        public void TestTrackNonExistentClaim()
        {
            
            var result = _controller.TrackClaim(999);

           
            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }
    }
}