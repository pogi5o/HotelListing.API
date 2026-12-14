using HotelListing.API.Data;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListing.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController : ControllerBase {
    private static List<Hotel> hotels = new List<Hotel> {
        new Hotel { Id = 1, Name = "Grand Plaze", Address = "123 Main St", Rating = 4.5 },
        new Hotel { Id = 2, Name = "Hotel Catalonia", Address = "456 Elm St", Rating = 3.8 },
        new Hotel { Id = 3, Name = "Barcelo Maya", Address = "789 Oak St", Rating = 4.2 }
    };
    // GET: api/<HotelsController>
    [HttpGet]
    public ActionResult<IEnumerable<Hotel>> Get() {
        return Ok(hotels);
    }

    // GET api/<HotelsController>/5
    [HttpGet("{id}")]
    public ActionResult<Hotel> Get(int id) {
        var hotel = hotels.FirstOrDefault(h => h.Id == id);
        if (hotel == null) {
            return NotFound();
        }
        return Ok(hotel);
    }

    // POST api/<HotelsController>
    [HttpPost]
    public ActionResult<Hotel> Post([FromBody] Hotel newHotel) {
        if (hotels.Any(h => h.Id == newHotel.Id)) {
            return BadRequest($"A hotel with Id {newHotel.Id} already exists.");
        }
        hotels.Add(newHotel);
        return CreatedAtAction(nameof(Get), new { id = newHotel.Id }, newHotel);
    }

    // PUT api/<HotelsController>/5
    [HttpPut("{id}")]
    public ActionResult<Hotel> Put(int id, [FromBody] Hotel updatedHotel) {
        var hotel = hotels.FirstOrDefault(h => h.Id == id);
        if (hotel == null) {
            return NotFound();
        }
        hotel.Name = updatedHotel.Name;
        hotel.Address = updatedHotel.Address;
        hotel.Rating = updatedHotel.Rating;
        return NoContent();
    }

    // DELETE api/<HotelsController>/5
    [HttpDelete("{id}")]
    public ActionResult Delete(int id) {
        var hotel = hotels.FirstOrDefault(h => h.Id == id);
        if (hotel == null) {
            return NotFound(new {message = "Hotel not found"});
        }
        hotels.Remove(hotel);
        return NoContent();
    }
}
