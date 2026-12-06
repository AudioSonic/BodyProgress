using BodyProgress.Server.Data;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BodyProgress.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MeasurementsController : ControllerBase
    {
        private static List<Measurement> _measurements = new List<Measurement>
        {
            new Measurement {Id=1, Date=DateTime.Now, Weight=106.5M, BodyFat=35.8M, Waist=104.7M, Chest=107.4M, Biceps=38.5M, Hips=115.5M, Thigh=62.3M, Calf=44.5M}
        };

    // GET: api/<MeasurementsController>
        [HttpGet]
        public ActionResult<IEnumerable<Measurement>> Get()
        {
            return Ok(_measurements);
        }

        // GET api/<MeasurementsController>/5
        [HttpGet("{id}")]
        public ActionResult<IEnumerable<Measurement>> Get(int id)
        {
            var measurement = _measurements.FirstOrDefault(x => x.Id == id);

            if(measurement == null)
            {
                return NotFound();
            }

            return Ok(measurement); 
        }

        // POST api/<MeasurementsController>
        [HttpPost]
        public ActionResult<Measurement> Post([FromBody] Measurement newMeasurement)
        {
            if(_measurements.Any(m => m.Id == newMeasurement.Id))
            {
                return BadRequest("Eine Messung mit der Id existiert bereits");
            }

            _measurements.Add(newMeasurement);

            return CreatedAtAction(nameof(Get), new {id=newMeasurement.Id}, newMeasurement);
        }

        // PUT api/<MeasurementsController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Measurement updatedMeasurement)
        {
            var existingMeasurement = _measurements.FirstOrDefault(m => m.Id == id);
            if(existingMeasurement == null)
            {
                return NotFound();
            }

            existingMeasurement.Date = DateTime.Now;
            existingMeasurement.Weight = updatedMeasurement.Weight;
            existingMeasurement.BodyFat = updatedMeasurement.BodyFat;
            existingMeasurement.Waist = updatedMeasurement.Waist;
            existingMeasurement.Chest = updatedMeasurement.Chest;
            existingMeasurement.Biceps = updatedMeasurement.Biceps;
            existingMeasurement.Hips = updatedMeasurement.Hips;
            existingMeasurement.Thigh = updatedMeasurement.Thigh;
            existingMeasurement.Calf = updatedMeasurement.Calf;

            return NoContent();
        }

        // DELETE api/<MeasurementsController>/5
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var measurementToDelete = _measurements.FirstOrDefault(m => m.Id == id);
            if(measurementToDelete == null)
            {
                return NotFound(new { message = "Messung nicht gefunden" });
            }

            _measurements.Remove(measurementToDelete);
            return NoContent();
        }
    }
}
