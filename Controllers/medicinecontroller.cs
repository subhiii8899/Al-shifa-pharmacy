using Microsoft.AspNetCore.Mvc;
using Al_shifa_pharmacy.models;
using Microsoft.AspNetCore.SignalR;
using System.Reflection.Metadata.Ecma335;
namespace Al_shifa_pharmacy.controllers;

[ApiController]
[Route("Api/[controller]")]


public class medicinecontroller : ControllerBase
{
    private static List<medicine> medicines = new List<medicine>


    {
       new medicine{Id=1,Name="Panadol",Category="Tablet",Manufacturer="GSK", Price=50, Stock=60,ExpiryDate=new DateTime(2028,4,1),Requiresprescription=false },
       new medicine{Id=2, Name="Augmenten",Category="Tablet",Manufacturer="GSK",Price=100, Stock=20,ExpiryDate=new DateTime(2028,8,1),Requiresprescription=true}
    };
    private static int nextId = 3;
    [HttpGet]
    public List<medicine> GetAll()
    {
        return medicines;
        
    }

    [HttpGet("{id}")]
    public ActionResult<medicine> GetById(int Id)
    {
        var searchedmedicine = medicines.FirstOrDefault(m => m.Id == Id);

        if (medicines == null)
        {
            return NotFound();
        }
        return searchedmedicine;
    }
    [HttpPost]
    public ActionResult<medicine> Add(medicine newMedicine)
    {
        if (string.IsNullOrWhiteSpace(newMedicine.Name) || (newMedicine.Price <= 0)){
            return BadRequest("name cannot be empty and price must be greater than 0");


        }
        newMedicine.Id = nextId;
        nextId++;
        medicines.Add(newMedicine);
        return CreatedAtAction(nameof(GetById), new { id = newMedicine.Id }, newMedicine);
    }
    [HttpPut("{id}")]
    public ActionResult<medicine>Update (int Id,  medicine updated)
    {
        var searchedmedicine = medicines.FirstOrDefault(m => m.Id == Id);
        if (searchedmedicine == null)
        {
            return NotFound("no medicine exists");
        }
        searchedmedicine.Name = updated.Name;
        searchedmedicine.Price = updated.Price;
        searchedmedicine.Category = updated.Category;
        searchedmedicine.Category = updated.Manufacturer;
        searchedmedicine.Stock = updated.Stock;
        searchedmedicine.Requiresprescription = updated.Requiresprescription;
        searchedmedicine.ExpiryDate = updated.ExpiryDate;

        return NoContent();

    }
    [HttpDelete("{id}")]
    public ActionResult Delete (int Id)
    {
        var searchedmedicine = medicines.FirstOrDefault(m => m.Id == Id);

        if (searchedmedicine == null)
        {
            return NotFound("no such medicine exists");

        }
        medicines.Remove(searchedmedicine);
        return Ok("request executed successfuly");
    }
    

    }
    
