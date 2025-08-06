// See https://aka.ms/new-console-template for more information
using System;
using System.Threading.Tasks; // Needed for async/await
using Microsoft.Playwright; // Playwright library

class Program
{
    public static async Task Main(string[] args)
    {
        var playwright = await Playwright.CreateAsync();
        var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
        var page = await browser.NewPageAsync();
        await page.GotoAsync("http://localhost:3000/auth/login");
       
       await page.GetByText("Welcome toCentry").ClickAsync();
       await page.GetByRole(AriaRole.Button, new() { Name = "Centry Identity" }).ClickAsync();
       await page.GetByPlaceholder("Username or email").ClickAsync();
       await page.GetByPlaceholder("Username or email").FillAsync("myuser");
       await page.GetByPlaceholder("Password").ClickAsync();
       await page.GetByPlaceholder("Password").FillAsync("myuser");
       await page.GetByRole(AriaRole.Button, new() { Name = "Sign In" }).ClickAsync();
       await page.GetByRole(AriaRole.Link, new() { Name = "Designation" }).ClickAsync();

       await page.GetByLabel("Create a new Employee").Locator("path").ClickAsync();
       await page.GetByPlaceholder("Enter designation title").ClickAsync();
       await page.GetByPlaceholder("Enter designation title").PressAsync("CapsLock");
       await page.GetByPlaceholder("Enter designation title").FillAsync("D006");
       await page.GetByPlaceholder("Enter description").ClickAsync();
       await page.GetByPlaceholder("Enter description").FillAsync("");
       await page.GetByPlaceholder("Enter description").PressAsync("CapsLock");
       await page.GetByPlaceholder("Enter description").FillAsync("QQQQ");
       await page.GetByLabel("Save").Locator("path").ClickAsync();
       await page.GetByRole(AriaRole.Button, new() { Name = "Save All" }).ClickAsync();

       await page.GetByRole(AriaRole.Row, new() { Name = "select-row-a3112a3d-bcaa-4449-4de5-08dd2a234041" }).GetByLabel("Update Items").ClickAsync();
       await page.GetByPlaceholder("Enter designation title").ClickAsync();
       await page.GetByPlaceholder("Enter designation title").FillAsync("D005");
       await page.GetByLabel("Save").ClickAsync();
       await page.GetByRole(AriaRole.Button, new() { Name = "Save All" }).ClickAsync();


       await page.GetByLabel("select-row-f543f7c7-911e-45f3-0e0e-08dd3122bfb8").CheckAsync();
       await page.GetByLabel("Delete").ClickAsync();
       await page.GetByRole(AriaRole.Button, new() { Name = "Yes, delete it!" }).ClickAsync();

      
        
    }
}

