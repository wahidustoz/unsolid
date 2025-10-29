using Unsolid.Models;
using Unsolid.Services;
using Microsoft.AspNetCore.Mvc;
using Unsolid.Interfaces;

namespace Unsolid.Controllers;

[ApiController]
public class CustomerController : ControllerBase
{
    private readonly IDataService _dataService;

    public CustomerController(IDataService dataService)
    {
        _dataService = dataService;
    }
    [HttpPost("customers")]
    public IActionResult CreateCustomer([FromBody] Models.CustomerCreateRequest request)
    {
        BusinessService.ValidateCustomer(request.Name, request.Email, request.Phone);

        var customer = new Models.Customer
        {
            Id = 0,
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address ?? string.Empty,
            RegistrationDate = DateTime.Now,
            TotalOrders = 0,
            TotalSpent = 0,
            IsVip = false,
            MembershipType = "Regular"
        };

        _dataService.AddCustomer(customer);
        return Created($"/customers/{customer.Id}", customer);
    }

    [HttpGet("customers/{id}")]
    public IActionResult GetCustomer(int id)
    {
        var customer = _dataService.GetCustomer(id);
        if (customer == null)
        {
            return NotFound(new { error = "Customer not found" });
        }
        return Ok(customer);
    }
}

